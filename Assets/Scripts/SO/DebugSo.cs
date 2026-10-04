using System;
using System.Collections.Generic;
using UnityEngine;

[ CreateAssetMenu( fileName = "DebugSo", menuName = "Scriptable Objects/DebugSo" ) ]
public class DebugSo : ScriptableObject
{
    [ SerializeField ] private List<Sprite> possibleAvatarSprites;
    [Header("Debug Actions")]
    [SerializeField] private int userIdToDelete = 0;
    [SerializeField] private int answerIdToDelete = 0;
    [SerializeField] private int playerId = 0;
    
    public int PlayerId => playerId;
    public List<Sprite> PossibleAvatarSprites => possibleAvatarSprites;
}