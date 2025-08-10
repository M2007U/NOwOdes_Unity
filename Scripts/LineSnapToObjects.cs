using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineSnapToObjects : MonoBehaviour
{
    [field: SerializeField] List<LineRenderer> LineList { get; set; }
    [field: SerializeField] int LineNodeCount { get; set; }
    [field: SerializeField] List<GameObject> SnapList { get; set; }
    [field: SerializeField] Vector3 SnapScatterMin { get; set; }
    [field: SerializeField] Vector3 SnapScatterMax { get; set; }

    private void OnEnable()
    {
        for(int i = 0; i < SnapList.Count ; i++ )
        {
            SnapList[i].transform.position = new Vector3
            (
                Random.Range(SnapScatterMin.x, SnapScatterMax.x),
                Random.Range(SnapScatterMin.y, SnapScatterMax.y),
                Random.Range(SnapScatterMin.z, SnapScatterMax.z)
            );
        }

        for(int i = 0; i < LineList.Count ; i++) //for every line, do this
        {
            LineList[i].positionCount = LineNodeCount;
            for(int j = 0; j < LineNodeCount ; j++)
            {
                LineList[i].SetPosition(j, SnapList[Random.Range(0, SnapList.Count)].transform.position);
            }
        }
    }
}
