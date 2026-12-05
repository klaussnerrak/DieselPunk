using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using UnityEngine.UI;


public class PlayerTrainScript : MonoBehaviour
{
    public static PlayerTrainScript instance;

    public TrainTrack mapEnd;
    public TrainTrack firstTrack;
    private NavMeshAgent agent;


    public List<Transform> pivotPoints = new List<Transform>();
    [SerializeField] private Button startButton;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float spriteAngleOffset = 0f;
    public float speed = 1f;

    // private int pivotIndex = 0;
    public int trackIndex = 0;
    //private Vector3 lastDirection;
    bool playerStart = false;
    public bool IsAtMapEnd = false; 

    public int wagonNumber = 0;


    //public GridManager gridManager;



    enum StateMachineType
    {
        Waiting,
        Moving,
        Finish
    }

    private StateMachineType state = StateMachineType.Waiting;


    public void StartPath()
    {
        Debug.Log("CLICKED");
        playerStart = true;
        
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        GameObject gridManagerObject = GameObject.Find("Grid");
        wagonNumber = 0;


        if (gridManagerObject != null)
        {
            GridManager.instance.AddToTrackTiles(firstTrack);
           
            //GridManager.instance.AddToTrackTiles(mapEnd);
        }

    }



    // Update is called once per frame
    void FixedUpdate()
    {
        if (state == StateMachineType.Waiting) Waiting();
        else if (state == StateMachineType.Moving) Moving();
        else if (state == StateMachineType.Finish) Finish();

    }


    private void Waiting()
    {
        //IsAtMapEnd = false;

        if (playerStart == true || TimerScript.instance.timeCounter <= 1)
        {
            state = StateMachineType.Moving;
            playerStart = false;            
            GridManager.instance.Track.Add(firstTrack);  
            TimerScript.instance.StartPlayCounter();
            AirStrikeSpawner.instance.StartAirstrike();
            AudioManager.instance.PlaySFX("TrainHorn");
        }

    }

    private void Moving()
    {
        //Debug.Log(trackIndex);       

        if (trackIndex >= GridManager.instance.Track.Count)
        {
            
            if (GridManager.instance.Track[trackIndex - 1] == mapEnd || TimerScript.instance.timeCounter < 1)
            {
                state = StateMachineType.Finish;
                TimerScript.instance.pauseTimer = true;
                IsAtMapEnd = true;
            }
            else if (GridManager.instance.Track[trackIndex - 1] != mapEnd)
                                  
            {
                GridManager.instance.UpdateMovingTrack(GridManager.instance.Track[trackIndex-1]);                
            }       
                    

            return;
        }



        Transform target = GridManager.instance.Track[trackIndex].transform;
        //Debug.Log(target.position);

        transform.position = Vector3.MoveTowards
        (
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        float distance = Vector3.Distance(transform.position, target.position);

        RotateTrain();

        if (distance < 0.1f)
        {
            if (trackIndex > 0) GridManager.instance.Track[trackIndex].TrackLocked = true;
            GridManager.instance.UpdateMovingTrack(GridManager.instance.Track[trackIndex]);
            
            //transport to Tunnel Out
            /*if(GridManager.instance.Track[trackIndex].type == TrackType.TunnelIn)
            {
                
                for(int index = 0; index<GridManager.instance.TrackTiles.Count; index++)
                {
                    if(GridManager.instance.TrackTiles[index].type == TrackType.TunnelOut)
                    
                    {
                        trackIndex++;
                        GridManager.instance.Track.Add(GridManager.instance.TrackTiles[index]);
                        transform.position = GridManager.instance.Track[trackIndex].transform.position;                   
                        
                    }                    
                }
            }*/

            trackIndex++;
        }
    }

    private void Finish()
    {
        if (TimerScript.instance.timeCounter > 1)
        {
            IsAtMapEnd = true;
            AirStrikeSpawner.instance.StopAirstrike();
            GameController.instance.WinCondition();            
            state = StateMachineType.Waiting;
            
        }
        else
        {
            //Debug.Log(IsAtMapEnd);
            IsAtMapEnd = true;
            AirStrikeSpawner.instance.StopAirstrike();
            GameController.instance.LoseCondition();            
            state = StateMachineType.Waiting;
            

        }
    }

    private void RotateTrain()
    {
        if (trackIndex >= GridManager.instance.Track.Count)
            return;

        Vector3 currentPoint = transform.position;
        Vector3 nextPoint = GridManager.instance.Track[trackIndex].transform.position;

        Vector3 direction = nextPoint - currentPoint;
        //direction = direction.normalized;

        if (direction.sqrMagnitude < 0.1f)
            return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle + spriteAngleOffset);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
            rotationSpeed * Time.deltaTime);

    }

    public void AddPlayerSpeed(float speedAmount)
    {
        speed += speedAmount;
        rotationSpeed += speedAmount; 
    } 
    
}

