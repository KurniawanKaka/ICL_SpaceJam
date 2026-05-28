using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonHandler : MonoBehaviour
{
    public void OnPress()
    {
        AudioManager.Instance.Play(AudioManager.SFXType.OnClick);
        SceneTransition.Instance.LoadScene("SampleScene");
        
    }
}
