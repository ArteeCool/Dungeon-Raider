using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Profile
{
    public class ProfileViewmodel : MonoBehaviour
    {
        [SerializeField] private Image _avatar;
        [SerializeField] private TextMeshProUGUI _username;
        [SerializeField] private TextMeshProUGUI _deaths;
        [SerializeField] private TextMeshProUGUI _roomsCleared;
        [SerializeField] private TextMeshProUGUI _mobsKilled;
        
        private void Start()
        {
            PlayFab.Instance.ProfileChanged += ViewProfile;
        }

        private void OnDisable()
        {
            PlayFab.Instance.ProfileChanged += ViewProfile;
        }

        private void ViewProfile(PlayerProfile profile)
        {
            //_avatar.sprite = profile.Avatar;
            //_username.text = profile.Username;
            //_deaths.text = profile.Deaths.ToString();
            //_roomsCleared.text = profile.RoomsCleared.ToString();
            //_mobsKilled.text = profile.MobsKilled.ToString();
        }
    }
}
