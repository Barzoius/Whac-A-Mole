using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;


[RequireComponent(typeof(ARRaycastManager), typeof(ARPlaneManager ))]
public class Spawner : MonoBehaviour
{

    public GameObject MoleHole;
    public GameObject Mole;
    public GameObject Bad_Mole;


    private List<GameObject> holes = new List<GameObject>();

    private ARRaycastManager raycastManager;
    private ARPlaneManager planeManager;

    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private Vector3 HoleScale = new Vector3(0.25f, 0.25f, 0.25f);



    public TMP_Text scoreText;



    public float moleSpawnInterval = 1.5f;

    private Coroutine moleSpawnRoutine;


    public int score = 0;

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
        planeManager = GetComponent<ARPlaneManager>();
    }

    private void UpdateScoreUI()
    {
        scoreText.text = "MoleMeter: " + score;
    }

    private void OnEnable()
    {
        EnhancedTouch.TouchSimulation.Enable();
        EnhancedTouch.EnhancedTouchSupport.Enable();
        EnhancedTouch.Touch.onFingerDown += FingerDown;
    }

    private void OnDisable()
    {
        EnhancedTouch.TouchSimulation.Disable();
        EnhancedTouch.EnhancedTouchSupport.Disable();
        EnhancedTouch.Touch.onFingerDown -= FingerDown;

    }

    private void FingerDown(EnhancedTouch.Finger finger)
    {
        if (finger.index != 0) return;

        Ray ray = Camera.main.ScreenPointToRay(finger.currentTouch.screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hitM))
        {
            if (hitM.collider.CompareTag("Mole"))
            {
                Destroy(hitM.collider.gameObject);
                score++;
                UpdateScoreUI();
                return;
            }
            else if(hitM.collider.CompareTag("BadMole"))
            {
                Destroy(hitM.collider.gameObject);
                score-=2;
                score = Mathf.Max(score, 0);
                UpdateScoreUI();
                return;
            }
        }

        
        if (holes.Count >= 4)
            return;

        if (raycastManager.Raycast(finger.currentTouch.screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            foreach (ARRaycastHit hit in hits)
            {
                if (holes.Count >= 4)
                    break;

                Pose pose = hit.pose;
                GameObject obj = Instantiate(MoleHole, pose.position, pose.rotation);
                obj.transform.localScale *= 0.45f;

                holes.Add(obj);

                if (holes.Count == 4 && moleSpawnRoutine == null)
                {
                    moleSpawnRoutine = StartCoroutine(SpawnMolesRandomly());
                }
            }
        }
    }


    private IEnumerator SpawnMolesRandomly()
    {
        while (true)
        {
            //random hole
            int index = Random.Range(0, holes.Count);
            GameObject hole = holes[index];

            GameObject prefab = (Random.value <= 0.8f) ? Mole : Bad_Mole;

            GameObject mole = Instantiate(prefab, hole.transform.position + Vector3.up * 0.05f, Quaternion.identity);
            mole.transform.localScale *= 0.25f; 

            Vector3 position = mole.transform.position;
            position.y = 0.0f;
            Vector3 camPos = Camera.main.transform.position;
            camPos.y = 0.0f;
            Vector3 direction = camPos - position;

            Quaternion targetRot = Quaternion.LookRotation(direction);
            mole.transform.rotation = targetRot;

            Destroy(mole, 1f);

            // wait before another spawn
            yield return new WaitForSeconds(moleSpawnInterval);
        }
    }

}

