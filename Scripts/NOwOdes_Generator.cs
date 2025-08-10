using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NOwOdes_Generator : MonoBehaviour
{
    [field: SerializeField] GameObject ParticlePrefab {  get; set; }
    [field: SerializeField] int ParticleMaxCount { get; set; }
    [field: SerializeField] List<GameObject> ParticlesList { get; set; }

    [field: SerializeField] float TimerInterval { get; set; } //what is the tme interval to spwan particles ?
    private float TimerCurrent {  get; set; }//keep track of current time;


    [field: SerializeField] GameObject SpawnerA {  get; set; }
    [field: SerializeField] GameObject SpawnerB { get; set; }
    [field: SerializeField] Vector2 ParticleLifeTimeFull { get; set; }

    [field: SerializeField] Material ParticleMeshMaterial { get; set; }
    [field: SerializeField] Material ParticleLineMaterial { get; set; }
    [field: SerializeField] Vector2 ParticleLineWidthStartToEnd { get; set; }
    [field: SerializeField] int ParticleLineConnectionMax {  get; set; }
    [field: SerializeField] float ParticleConnectionRadius { get; set; }


    [field: SerializeField] public Vector3 ParticleSwimVelocityMin { get; set; }
    [field: SerializeField] public Vector3 ParticleSwimVelocityMax { get; set; }
    [field: SerializeField] public Vector2 ParticleSwimTimerFull { get; set; }

    [field: SerializeField] float ParticleCoreGravity { get; set; }
    [field: SerializeField] Vector2 ParticleChargeForce { get; set; }

    


    


    private void Update()
    {
        if(TimerCurrent < 0)
        {
            TimerCurrent = TimerInterval;//reset timer

            if (ParticlesList.Count < ParticleMaxCount)
            {
                GameObject newParticle = Instantiate(ParticlePrefab);

                newParticle.GetComponent<MeshRenderer>().material = ParticleMeshMaterial;

                NOwOdes_Particles newParticleComponent = newParticle.GetComponent<NOwOdes_Particles>();

                newParticleComponent.LifeTimeFull = ParticleLifeTimeFull;
                newParticleComponent.LifeTimeCurrent = 0.0f;
                newParticleComponent.SpawnerA = SpawnerA;
                newParticleComponent.SpawnerB = SpawnerB;

                newParticleComponent.LineMaterial = ParticleLineMaterial;
                newParticleComponent.LineWidthStartToEnd = ParticleLineWidthStartToEnd;
                newParticleComponent.LineConnectionMax = ParticleLineConnectionMax;
                newParticleComponent.LineConnectionRadius = ParticleConnectionRadius;

                newParticleComponent.swimVelocityMin = ParticleSwimVelocityMin;
                newParticleComponent.swimVelocityMax = ParticleSwimVelocityMax;
                newParticleComponent.swimTimerFull = ParticleSwimTimerFull;
                newParticleComponent.swimTimerCurrent = 0.0f;

                newParticleComponent.gravityPivot = this.gameObject.transform;
                newParticleComponent.gravityScaler = ParticleCoreGravity;

                newParticleComponent.chargeForce = Random.Range(ParticleChargeForce.x, ParticleChargeForce.y);

                SphereCollider newParticleCollider = newParticle.GetComponent<SphereCollider>();
                newParticleCollider.radius = ParticleConnectionRadius;

                ParticlesList.Add(newParticle);
            }

        }
        else
        {
            TimerCurrent -= Time.deltaTime;
        }
    }
}
