#if UNITY_EDITOR

using System;
using UnityEditor;

namespace SFB {
    public class StandaloneFileBrowserEditor : IStandaloneFileBrowser  {
        public string[] OpenFilePanel(string title, string directory, ExtensionFilter[] extensions, Boolean multiselect) {
            String path = "";

            if (extensions == null) {
                path = EditorUtility.OpenFilePanel(title, directory, "");
            }
            else {
                path = EditorUtility.OpenFilePanelWithFilters(title, directory, GetFilterFromFileExtensionList(extensions));
            }

            return String.IsNullOrEmpty(path) ? new String[0] : new[] { path };
        }

        public void OpenFilePanelAsync(String title, String directory, ExtensionFilter[] extensions, Boolean multiselect, Action<String[]> cb) {
            cb.Invoke(OpenFilePanel(title, directory, extensions, multiselect));
        }

        public String[] OpenFolderPanel(String title, String directory, Boolean multiselect) {
            var path = EditorUtility.OpenFolderPanel(title, directory, "");
            return String.IsNullOrEmpty(path) ? new String[0] : new[] {path};
        }

        public void OpenFolderPanelAsync(String title, String directory, Boolean multiselect, Action<String[]> cb) {
            cb.Invoke(OpenFolderPanel(title, directory, multiselect));
        }

        public String SaveFilePanel(String title, String directory, String defaultName, ExtensionFilter[] extensions) {
            var ext = extensions != null ? extensions[0].Extensions[0] : "";
            var name = String.IsNullOrEmpty(ext) ? defaultName : defaultName + "." + ext;
            return EditorUtility.SaveFilePanel(title, directory, name, ext);
        }

        public void SaveFilePanelAsync(String title, String directory, String defaultName, ExtensionFilter[] extensions, Action<String> cb) {
            cb.Invoke(SaveFilePanel(title, directory, defaultName, extensions));
        }

        // EditorUtility.OpenFilePanelWithFilters extension filter format
        private static String[] GetFilterFromFileExtensionList(ExtensionFilter[] extensions) {
            var filters = new String[extensions.Length * 2];
            for (Int32 i = 0; i < extensions.Length; i++) {
                filters[(i * 2)] = extensions[i].Name;
                filters[(i * 2) + 1] = String.Join(",", extensions[i].Extensions);
            }
            return filters;
        }
    }
}

#endif
