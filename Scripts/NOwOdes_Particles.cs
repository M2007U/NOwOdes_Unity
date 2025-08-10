using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class NOwOdes_Particles : MonoBehaviour
{
    //lifetime
    [field: SerializeField] public Vector2 LifeTimeFull { get; set; }
    [field: SerializeField] public float LifeTimeCurrent { get; set; }
    [field: SerializeField] public GameObject SpawnerA { get; set; }
    [field: SerializeField] public GameObject SpawnerB { get; set; }

    //for line connections
    [field:SerializeField] List<GameObject> CollisionList { get; set; }
    [field:SerializeField] List<GameObject> LineList { get; set; }
    [field: SerializeField] public Material LineMaterial { get; set; }
    [field: SerializeField] public Vector2 LineWidthStartToEnd { get; set; }
    [field: SerializeField] public int LineConnectionMax { get; set; }
    [field: SerializeField] public float LineConnectionRadius { get; set; }

    //for random swimming
    [field:SerializeField] public Vector3 swimVelocityCurrent {  get; set; }
    [field: SerializeField] public Vector3 swimVelocityMin { get; set; }
    [field: SerializeField] public Vector3 swimVelocityMax { get; set; }
    [field:SerializeField] public Vector2 swimTimerFull { get; set; }
    [field: SerializeField] public float swimTimerCurrent { get; set; }
    [field: SerializeField] public float gravityScaler { get; set; }
    [field: SerializeField] public Transform gravityPivot { get; set; }
    [field: SerializeField] public float chargeForce { get; set; }



    private void OnTriggerEnter(Collider other)
    {
        CollisionList.Add(other.gameObject);
        MainTainLines();
    }

    private void OnTriggerExit(Collider other)
    {
        CollisionList.Remove(other.gameObject);
        MainTainLines();
    }

    private void MainTainLines()
    {
        bool JobDone = false;

        while (JobDone == false)
        {
            if (LineList.Count < CollisionList.Count) //if the lines are not enough
            {
                //maximum line count reached ?
                if(LineList.Count < LineConnectionMax)
                {
                    //make more lines
                    GameObject newLineObject = new GameObject();
                    newLineObject.transform.parent = this.transform;
                    newLineObject.transform.position = this.transform.position;
                    newLineObject.AddComponent<LineRenderer>();
                    newLineObject.GetComponent<LineRenderer>().positionCount = 2;
                    newLineObject.GetComponent<LineRenderer>().material = LineMaterial;
                    newLineObject.GetComponent<LineRenderer>().startWidth = LineWidthStartToEnd.x;
                    newLineObject.GetComponent<LineRenderer>().endWidth = LineWidthStartToEnd.y;
                    LineList.Add(newLineObject);
                }
                else
                {
                    //not gonna make more lines, too much lines
                    JobDone = true;
                }
            }
            else if (CollisionList.Count < LineList.Count) //if there are too much lines
            {
                //start remove lines
                GameObject catchGO = LineList[0];
                LineList.RemoveAt(0);
                Destroy(catchGO);
            }
            else if (CollisionList.Count == LineList.Count)
            {
                JobDone = true;
            }
        }
    }

    private void Update()
    {
        //for line connections
        for (int i = 0; i < LineList.Count; i++)
        {
            LineList[i].GetComponent<LineRenderer>().SetPosition(0,this.gameObject.transform.position);
            LineList[i].GetComponent<LineRenderer>().SetPosition(1, CollisionList[i].transform.position);
        }

        //for random swiming
        this.gameObject.transform.position = this.gameObject.transform.position + swimVelocityCurrent * Time.deltaTime;
        swimTimerCurrent -= Time.deltaTime;
        if(swimTimerCurrent < 0)
        {
            swimTimerCurrent = Random.Range(swimTimerFull.x, swimTimerFull.y);
            swimVelocityCurrent = new Vector3
            (
                Random.Range(swimVelocityMin.x, swimVelocityMax.x),
                Random.Range(swimVelocityMin.y, swimVelocityMax.y),
                Random.Range(swimVelocityMin.z, swimVelocityMax.z)
            );
        }

        //don't go too far...
        Vector3 CoreGravityP0 = gravityPivot.position - this.transform.position;
        Vector3 CoreGravityP1 = CoreGravityP0.normalized;
        Vector3 CoreGravityP2 = CoreGravityP1 * gravityScaler;
        this.gameObject.transform.position = this.gameObject.transform.position + CoreGravityP2 * Time.deltaTime ;

        //interactions with other particles
        Vector3 chargeForceAcum = Vector3.zero;
        for(int i = 0; i < CollisionList.Count; i++)
        {
            Vector3 difference = this.gameObject.transform.position - CollisionList[i].transform.position;
            chargeForceAcum += difference.normalized * (LineConnectionRadius - difference.magnitude)/LineConnectionRadius ;
        }
        this.gameObject.transform.position += chargeForceAcum * chargeForce * Time.deltaTime;


        //update LifeTime
        LifeTimeCurrent -= Time.deltaTime;
        if(LifeTimeCurrent < 0)
        {
            CollisionList.Clear();
            for(int i = 0; i < LineList.Count; i++) { Destroy(LineList[i]); }
            LineList.Clear();

            this.gameObject.transform.position = new Vector3
            (
                Random.Range(SpawnerA.transform.position.x, SpawnerB.transform.position.x),
                Random.Range(SpawnerA.transform.position.y, SpawnerB.transform.position.y),
                Random.Range(SpawnerA.transform.position.z, SpawnerB.transform.position.z)
            );

            LifeTimeCurrent = Random.Range(LifeTimeFull.x,LifeTimeFull.y);



        }


            
    }
}
