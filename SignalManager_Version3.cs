using System.Collections.Generic;
using System.IO;

namespace SignalMultiOpener
{
    public class SignalManager
    {
        public List<SignalInstance> Instances { get; private set; } = new List<SignalInstance>();
        public static string DataRoot = "SignalData";

        public void LoadAll(List<string> names = null)
        {
            Instances.Clear();
            if (!Directory.Exists(DataRoot)) Directory.CreateDirectory(DataRoot);
            var dirs = Directory.GetDirectories(DataRoot);
            if (names == null || names.Count == 0)
            {
                foreach (var dir in dirs)
                    Instances.Add(new SignalInstance(Path.GetFileName(dir), dir));
            }
            else
            {
                foreach (var name in names)
                {
                    var dir = Path.Combine(DataRoot, name);
                    if (Directory.Exists(dir))
                        Instances.Add(new SignalInstance(name, dir));
                }
            }
        }

        public void AddInstance(string customName)
        {
            string dir = Path.Combine(DataRoot, customName);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            Instances.Add(new SignalInstance(customName, dir));
        }

        public void DeleteInstance(string customName)
        {
            var inst = Instances.Find(x => x.CustomName == customName);
            if (inst != null)
            {
                inst.Close();
                Directory.Delete(inst.DataDir, true);
                Instances.Remove(inst);
            }
        }

        public List<string> GetAllNames()
        {
            var list = new List<string>();
            foreach (var inst in Instances) list.Add(inst.CustomName);
            return list;
        }
    }
}