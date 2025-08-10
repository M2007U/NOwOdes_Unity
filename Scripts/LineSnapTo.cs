using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineSnapTo : MonoBehaviour
{
    [field: SerializeField] List<GameObject> SnapList { get; set; }

    private void OnEnable()
    {
        LineRenderer lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.positionCount = SnapList.Count;

        for(int i = 0; i < SnapList.Count ; i++)
        {
            lineRenderer.SetPosition(i, SnapList[i].transform.position);
        }
    }
}
