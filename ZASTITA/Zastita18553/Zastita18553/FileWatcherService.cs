using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zastita18553
{
    public class FileWatcherService
    {
        private FileSystemWatcher watcher;

        public event Action<string> FileCreated;

        public void Start(string targetFolder)
        {
            watcher = new FileSystemWatcher(targetFolder);
            watcher.Created += (s, e) =>
            {
                if (e.ChangeType == WatcherChangeTypes.Created)
                    FileCreated?.Invoke(e.FullPath);
            };
            watcher.EnableRaisingEvents = true;
        }

        public void Stop()
        {
            if(watcher != null)
            {
                watcher.EnableRaisingEvents = false;
                watcher.Dispose();
            }
        }
    }
}
