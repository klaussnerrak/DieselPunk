using UnityEngine;

public class TunelScript : MonoBehaviour
{
    public TrainTrack TunelOut;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnCollisionEnter2D(Collision2D col)
    {
        Debug.Log(col.gameObject.name);

        if(GridManager.instance.Track[PlayerTrainScript.instance.trackIndex].type == TrackType.TunnelIn)
        {       
                   
            //PlayerTrainScript.instance.trackIndex++;
            GridManager.instance.Track.Add(TunelOut);
            PlayerTrainScript.instance.transform.position = TunelOut.transform.position;         
            PlayerTrainScript.instance.trackIndex++;          
                    
        }        
    }

}
