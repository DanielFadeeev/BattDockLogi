using System;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Web.Script.Serialization;

namespace TaskbarLogiBattery
{
    // No timers or startup checks. Only the Updates menu initiates network access.
    internal sealed class ManualUpdate
    {
        const string Repository = "DanielFadeeev/TaskbarLogiBattery";
        const string Api = "https://api.github.com/repos/" + Repository + "/releases/latest";
        public const string Releases = "https://github.com/" + Repository + "/releases";
        const string Binary = "TaskbarLogiBattery.exe";
        const int MaxBytes = 16 * 1024 * 1024;

        public static readonly Version Current = typeof(ManualUpdate).Assembly.GetName().Version;
        public readonly Version Version;
        readonly string url, digest;
        readonly int size;

        sealed class Release
        {
            public string tag_name { get; set; }
            public bool draft { get; set; }
            public bool prerelease { get; set; }
            public Asset[] assets { get; set; }
        }

        sealed class Asset
        {
            public string name { get; set; }
            public string browser_download_url { get; set; }
            public string digest { get; set; }
            public int size { get; set; }
        }

        ManualUpdate(Version version, string url, string digest, int size)
        {
            Version = version;
            this.url = url;
            this.digest = digest;
            this.size = size;
        }

        public static ManualUpdate Check()
        {
            // The Framework compiler targets an older runtime with legacy TLS defaults.
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            byte[] bytes = Read(Api, 1024 * 1024, false);
            return Parse(System.Text.Encoding.UTF8.GetString(bytes));
        }

        internal static ManualUpdate Parse(string json)
        {
            Release release = new JavaScriptSerializer().Deserialize<Release>(json);
            Version v;
            if (release == null || release.draft || release.prerelease || release.tag_name == null ||
                !release.tag_name.StartsWith("v", StringComparison.Ordinal) ||
                !System.Version.TryParse(release.tag_name.Substring(1), out v) ||
                v.Build < 0 || v.Revision >= 0 || release.tag_name != "v" + v.ToString())
                throw new InvalidDataException();

            // Construct the address locally. Never follow an arbitrary asset URL from JSON.
            string expected = Releases + "/download/" + release.tag_name + "/" + Binary;
            foreach (Asset asset in release.assets ?? new Asset[0])
            {
                if (asset.name != Binary) continue;
                if (asset.browser_download_url != expected || asset.size <= 0 || asset.size > MaxBytes ||
                    asset.digest == null || !System.Text.RegularExpressions.Regex.IsMatch(
                        asset.digest, @"\Asha256:[0-9a-fA-F]{64}\z"))
                    throw new InvalidDataException();
                return new ManualUpdate(new Version(v.Major, v.Minor, v.Build, 0),
                    expected, asset.digest.Substring(7), asset.size);
            }
            throw new InvalidDataException();
        }

        static byte[] Read(string address, int limit, bool allowAssetRedirect)
        {
            for (int hop = 0; hop < 2; hop++)
            {
                var request = (HttpWebRequest)WebRequest.Create(address);
                request.UserAgent = "TaskbarLogiBattery/" + Current.ToString(3);
                request.AllowAutoRedirect = false;
                request.Timeout = request.ReadWriteTimeout = 20000;
                using (var response = (HttpWebResponse)request.GetResponse())
                {
                    if (allowAssetRedirect && hop == 0 && response.StatusCode == HttpStatusCode.Found)
                    {
                        Uri target;
                        if (!Uri.TryCreate(response.Headers["Location"], UriKind.Absolute, out target) ||
                            target.Scheme != "https" || !target.IsDefaultPort || target.UserInfo.Length != 0 ||
                            target.Host != "release-assets.githubusercontent.com")
                            throw new InvalidDataException();
                        address = target.AbsoluteUri;
                        continue;
                    }
                    if (response.StatusCode != HttpStatusCode.OK || response.ContentLength > limit)
                        throw new InvalidDataException();
                    using (Stream input = response.GetResponseStream())
                    using (var output = new MemoryStream())
                    {
                        var buffer = new byte[16384];
                        int count;
                        while ((count = input.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            if (output.Length + count > limit) throw new InvalidDataException();
                            output.Write(buffer, 0, count);
                        }
                        return output.ToArray();
                    }
                }
            }
            throw new InvalidDataException();
        }

        public byte[] Download()
        {
            return Read(url, size, true);
        }

        // Called on the UI thread after download, so closing the app cancels installation.
        public string Install(byte[] bytes, string executable)
        {
            if (Version <= Current || bytes.Length != size) throw new InvalidDataException();
            using (var sha = SHA256.Create())
            {
                string actual = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
                if (!string.Equals(actual, digest, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException();
            }

            string suffix = Guid.NewGuid().ToString("N");
            string staged = executable + "." + suffix + ".tmp";
            string backup = executable + "." + Current.ToString(3) + "." + suffix + ".bak";
            try
            {
                using (var file = new FileStream(staged, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    file.Write(bytes, 0, bytes.Length);
                AssemblyName candidate = AssemblyName.GetAssemblyName(staged);
                if (candidate.Name != "TaskbarLogiBattery" || candidate.Version != Version)
                    throw new InvalidDataException();

                // Windows permits renaming a running executable. Keep the previous copy for recovery.
                File.Move(executable, backup);
                try { File.Move(staged, executable); }
                catch
                {
                    File.Move(backup, executable);
                    throw;
                }
                return backup;
            }
            finally { if (File.Exists(staged)) File.Delete(staged); }
        }
    }
}
