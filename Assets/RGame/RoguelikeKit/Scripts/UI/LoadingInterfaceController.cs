#region

using System.Collections;
using RGame.Framework;
using UnityEngine;

#endregion

namespace RGame.RoguelikeKit
{
    public class LoadingInterfaceController : MonoBehaviour
    {
        [SerializeField] private GameObject mLoadingInterface;
        [SerializeField] private GameObject mCamera;
        private Coroutine pendingHide;

        [Header("Listening on")] [SerializeField]
        private BoolEventChannelSO mToggleLoadingScreenEvent;

        private void OnEnable()
        {
            mToggleLoadingScreenEvent.RegisterListener(ToggleLoadingScreen);
        }

        private void OnDisable()
        {
            mToggleLoadingScreenEvent.UnregisterListener(ToggleLoadingScreen);
            if(pendingHide!=null){StopCoroutine(pendingHide);pendingHide=null;}
        }

        private void ToggleLoadingScreen(bool _state)
        {
            if(pendingHide!=null){StopCoroutine(pendingHide);pendingHide=null;}
            if (!_state)
                pendingHide=StartCoroutine(DelayDeActive());
            else
            {
                mLoadingInterface.SetActive(true);
                mCamera.SetActive(true);
            }
        }

        private IEnumerator DelayDeActive()
        {
            // Restored runs pause immediately. The loading camera must still
            // release its black clear pass without waiting for gameplay time.
            yield return new WaitForSecondsRealtime(1f);

            mLoadingInterface.SetActive(false);

            mCamera.SetActive(false);
            pendingHide=null;
        }
    }
}
