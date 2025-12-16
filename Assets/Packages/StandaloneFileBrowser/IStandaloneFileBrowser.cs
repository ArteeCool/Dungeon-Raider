using System;

namespace SFB {
    public interface IStandaloneFileBrowser {
        String[] OpenFilePanel(String title, String directory, ExtensionFilter[] extensions, Boolean multiselect);
        String[] OpenFolderPanel(String title, String directory, Boolean multiselect);
        String SaveFilePanel(String title, String directory, String defaultName, ExtensionFilter[] extensions);

        void OpenFilePanelAsync(String title, String directory, ExtensionFilter[] extensions, Boolean multiselect, Action<String[]> cb);
        void OpenFolderPanelAsync(String title, String directory, Boolean multiselect, Action<String[]> cb);
        void SaveFilePanelAsync(String title, String directory, String defaultName, ExtensionFilter[] extensions, Action<String> cb);
    }
}
