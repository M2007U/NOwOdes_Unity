using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomScatter : MonoBehaviour
{
    [field: SerializeField] List<GameObject> ScatterList { get; set; }
    [field: SerializeField] Vector3 ScatterRangeMin { get; set; }
    [field: SerializeField] Vector3 ScatterRangeMax { get; set; }

    private void OnEnable()
    {
        for(int i = 0; i < ScatterList.Count; i++)
        {
            ScatterList[i].transform.position = new Vector3
            (
                Random.Range(ScatterRangeMin.x, ScatterRangeMax.x),
                Random.Range(ScatterRangeMin.y, ScatterRangeMax.y),
                Random.Range(ScatterRangeMin.z, ScatterRangeMax.z)
            );
        }
    }

}
