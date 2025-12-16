using System;
using System.IO;
using SFB;
using UnityEngine;

namespace Profile
{
    public class ImageLoader : MonoBehaviour
    {
        private Renderer _avatarRenderer;

        public void LoadImageFromPc()
        {
            String[] filePath = StandaloneFileBrowser.OpenFilePanel("Select avatar image", "", new []{new ExtensionFilter("Image", "png", "jpg")}, false);

            Load(filePath[0]);
        }
        
        public void Load(String filePath)
        {
            if (!File.Exists(filePath)) return;

            Byte[] fileData = File.ReadAllBytes(filePath);
            
            Texture2D texture = new Texture2D(2, 2);
            texture.LoadImage(fileData);

            _avatarRenderer.material.mainTexture = texture;
        }
    }
}