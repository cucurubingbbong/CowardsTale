using UnityEngine;

public class PrologueController : MonoBehaviour
{
    private void OnEnable()
    {
        EventBus.Subscribe<SceneLoadedEvent>(PrologueStart);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<SceneLoadedEvent>(PrologueStart);
    }
    private void PrologueStart(SceneLoadedEvent e)
    {
        if(e.SceneName != SceneName.Prologue) Debug.LogWarning($"잘못된 씬 {e.SceneName}");

        Character plyerCharacter = new Character("Fai", new UnitStat(100, 10, 5, 3, 1));
        DataManager.Instance.SetPlayerCharacter(plyerCharacter);
        GameSceneManager.Instance.LoadScene(SceneName.Game);
    }
}
