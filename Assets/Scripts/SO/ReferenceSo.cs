using UnityEngine;
using UnityEngine.Serialization;

[ CreateAssetMenu( fileName = "ReferenceSo", menuName = "Scriptable Objects/ReferenceSo" ) ]
public class ReferenceSo : ScriptableObject
{
    [ SerializeField ] private ParamsSo paramsSo;
    [SerializeField] private DebugSo debugSo;

    public ParamsSo ParamsSo => paramsSo;
    public DebugSo DebugSo => debugSo;
}