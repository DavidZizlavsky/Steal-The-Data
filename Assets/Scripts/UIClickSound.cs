using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

// AI: vytvoř mi skript, který spustí po kliknutí na všechna tlačítka audio clip

// Patří na Canvas. Přidá zvuk kliknutí všem tlačítkům pod ním.
public class UIClickSound : MonoBehaviour
{
    private void Start()
    {
        Player.Instance.clickAudioSource.ignoreListenerPause = true; // hraje i při AudioListener.pause

        foreach (Button button in GetComponentsInChildren<Button>(true))
            button.onClick.AddListener(() => Player.Instance.clickAudioSource.PlayOneShot(Player.Instance.clickAudioSource.clip));
    }
}