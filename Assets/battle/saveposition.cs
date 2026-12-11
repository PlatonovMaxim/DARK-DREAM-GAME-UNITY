using System.Collections;
using UnityEngine;

public class PlayerReturnToSavedPosition : MonoBehaviour
{
    private IEnumerator Start()
    {
        // ждём кадр, чтобы Player успел появиться после загрузки сцены
        yield return null;

        if (!BattleData.HasReturnPosition) yield break;
        if (Player.Instance == null) yield break;

        Player.Instance.transform.position = BattleData.ReturnPlayerPosition;

        // сбрасываем флаг, чтобы не телепортировало каждый раз
        BattleData.HasReturnPosition = false;
    }
}