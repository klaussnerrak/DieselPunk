using UnityEngine;

public class TrainWagonScript : MonoBehaviour
{ 
    [SerializeField] private float followSpeed = 1f;
   // [SerializeField] private float followDistance = 10f; 
    [SerializeField] private Transform train;
     [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float spriteAngleOffset = 0f;
    public int wagonIndex;    
    public int trackIndex = 0;
    //private bool isFollowing = true;

    private bool trainTunelOut = false; 
    private int tunelCounter = 0;

   
    void Update()
    {
        if (PlayerTrainScript.instance.IsAtMapEnd)
        {
            //isFollowing = false;
            
            //Debug.Log("Destroy");
            Destroy(gameObject);
        }
        
        /*if (!isFollowing || train == null)
            return;*/

        
        followSpeed = PlayerTrainScript.instance.speed;

        /*if (trackIndex == GridManager.instance.Track.Count-wagonIndex)
        {
            trackIndex--;
        } */
        
        if(GridManager.instance.Track[PlayerTrainScript.instance.trackIndex-1].type == TrackType.TunnelOut)
        {
            transform.position = GridManager.instance.Track[PlayerTrainScript.instance.trackIndex-1].transform.position; 
            trainTunelOut = true;                    
            tunelCounter = PlayerTrainScript.instance.trackIndex;
            GetComponent<Renderer>().enabled = false;
        }
        
        if(trainTunelOut)
        {
            int targetIndex = PlayerTrainScript.instance.trackIndex - tunelCounter;
            if(targetIndex == wagonIndex)
            {
                trainTunelOut = false;
                GetComponent<Renderer>().enabled = true;    
            }
            //Debug.Log("Counter");
        }
        else
        {
            trackIndex = PlayerTrainScript.instance.trackIndex - wagonIndex;

            if (trackIndex == GridManager.instance.Track.Count-wagonIndex)
            {
                trackIndex--;
            } 

            Vector3 targetPosition = GridManager.instance.Track[trackIndex].transform.position;

            //Debug.Log(trackIndex +" "+ PlayerTrainScript.instance.trackIndex);  

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, followSpeed * Time.deltaTime);        
            RotateTrain();
            float distance = Vector3.Distance(transform.position, targetPosition);      
        

            /*if (distance < 0.1f)
            {                
                trackIndex++;
            }  */
        }          
    } 

    public void SetTrain(Transform trainTransform)
    {
        train = trainTransform;
    }

    void OnDestroy()
    {
        //isFollowing = false;
        train = null;
    }

    private void RotateTrain()
    {      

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
}
