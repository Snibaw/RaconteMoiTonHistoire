using UnityEngine;

[CreateAssetMenu(fileName = "ParamsSo", menuName = "Scriptable Objects/ParamsSo")]
public class ParamsSo : ScriptableObject
{
    [ Header( "Question background" ) ]
    [ SerializeField ] private float answeredAlpha = 0.6f;
    [ SerializeField ] private float unansweredAlpha = 1f;
}
