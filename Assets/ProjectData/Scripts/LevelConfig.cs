using UnityEngine;
using UnityEngine.UI;

// Right click in Project > Create > FlipStrike > Level Config
[CreateAssetMenu(menuName = "FlipStrike/Level Config")]
public class LevelConfig : ScriptableObject
{
    public int levelNumber = 1;
    public int flipsNeeded = 2;
    public Sprite targetIcon;
    public float timeLimit = 30f;
    public float targetSpeed = 1.5f;   // world units / sec
    public float targetScale = 1.5f;   // root scale of the target
    [TextArea] public string hint = "Target is faster and smaller";
}
