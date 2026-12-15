
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;


public class DraggableItem : TrainTrack
{
    //public GridManager gridManager;
    [SerializeField] private GameObject selectedTrack;
    public bool isTrainMoving = false;
    private Vector3 offset;
    private Grid targetGrid;
    private Tilemap tilemap;
    private Vector3 initialPosition;
    private Vector3 itemLastPosition;
    private int trackIndex = -1;
    private TrainTrackShop trainTrackShop;
    private RectTransform deleteAreaRect;
    private Canvas deleteAreaCanvas;
    private Camera mainCamera;
    private readonly List<RaycastResult> uiRaycastResults = new List<RaycastResult>();



    void Start()
    {
        mainCamera = Camera.main;
        trainTrackShop = FindFirstObjectByType<TrainTrackShop>();
        targetGrid = FindFirstObjectByType<Grid>();
        GameObject tilemapObject = GameObject.Find("Tilemap");
        GameObject gridManagerObject = GameObject.Find("Grid");


        if (tilemapObject != null)
        {
            tilemap = tilemapObject.GetComponent<Tilemap>();
        }
        else
        {
            Debug.LogError("Tilemap not found");
        }

        initialPosition = this.transform.position;
        itemLastPosition = transform.position;

        GameObject deleteObj = GameObject.FindGameObjectWithTag("DeleteTrackArea");
        if (deleteObj != null)
        {
            deleteAreaRect = deleteObj.GetComponent<RectTransform>();
            deleteAreaCanvas = deleteObj.GetComponentInParent<Canvas>();
        }


    }

    void Update()
    {
        if (this.isDragging && TrackLocked == false)
        {
            Vector3 mousePosition = GetMouseWorldPosition();
            transform.position = mousePosition + offset;

        }
    }

    private void OnMouseDown()
    {
        if (IsBlockedByUI())
        {
            return;
        }

        //if (isTrainMoving) return;
        if (TrackLocked == false)
        {
            this.isDragging = true;
            offset = transform.position - GetMouseWorldPosition();

        }

    }

    private void OnMouseUp()
    {
        this.isDragging = false;
        if (!CheckTrackDeleteArea())
        {
            if (SnapTileToGrid() && GridManager.instance.IsNewTrack(this))
            {
                GridManager.instance.AddToTrackTiles(this);
                trackIndex = GridManager.instance.TrackTiles.Count - 1;
            }
        }
    }

    private void OnMouseOver()
    {
        if (IsBlockedByUI())
        { return; }
        
        if (Input.GetMouseButtonDown(1) && !this.isDragging && !isTrainMoving)
        {
            RotateTrack();
        }
    }

    private void RotateTrack()
    {

        if (!TrackLocked)
        {
            transform.Rotate(0f, 0f, 90f);

            if (TryGetComponent<BoxCollider2D>(out var collider))
            {
                //Debug.Log(type);
                collider.enabled = false;
                collider.enabled = true;
            }
            GridManager.instance.updateRotation(this);

        }

    }

    private bool IsBlockedByUI()
    {
        if (EventSystem.current == null) return false;

        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };
        uiRaycastResults.Clear();
        EventSystem.current.RaycastAll(eventData, uiRaycastResults);

        foreach (RaycastResult result in uiRaycastResults)
        {
            if (result.gameObject.GetComponentInParent<TrainTrackShop>() == null)
            {
                return true;
            }
        }

        return false;
    }

    private Vector3 GetMouseWorldPosition()
    {
        // Vector3 mousePoint = Input.mousePosition;
        // mousePoint.z = Mathf.Abs(Camera.main.transform.position.z);
        // return Camera.main.ScreenToWorldPoint(mousePoint);
        if (mainCamera == null) mainCamera = Camera.main;
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = Mathf.Abs(mainCamera.transform.position.z);
        return mainCamera.ScreenToWorldPoint(mousePoint);
    }

    public bool SnapTileToGrid()
    {
        if (targetGrid == null) return false;

        Vector3Int cellPosition = targetGrid.WorldToCell(transform.position);

        if (IsValidPlace(cellPosition) && TrackLocked == false)
        {
            Vector3 snappedPosition = targetGrid.CellToWorld(cellPosition);

            snappedPosition.x += targetGrid.cellSize.x / 2;
            snappedPosition.y += targetGrid.cellSize.y / 2;
            snappedPosition.z = 0f;

            transform.position = snappedPosition;
            itemLastPosition = transform.position;

            if (TryGetComponent<SpriteRenderer>(out var sr))
            {
                switch (this.type)
                {
                    case TrackType.Bomb:
                        sr.sortingOrder = 5;
                        break;
                    case TrackType.Bridge:
                        sr.sortingOrder = 4;
                        break;
                    default:
                        sr.sortingOrder = 1;
                        break;
                }
            }

            if (this.type == TrackType.Bomb)
            {
                animator.SetBool("BombExplosion", true);
                AudioManager.instance.PlaySFX("BombExplosion");
                Destroy(gameObject, 1f);
            }

            if (trackIndex >= 0 && trackIndex < GridManager.instance.TrackTiles.Count)
            {
                GridManager.instance.TrackTiles[trackIndex].transform.position = itemLastPosition;
            }
            return true;
        }
        else
        {
            transform.position = itemLastPosition;
            return false;
        }
    }

    // private bool CheckTrackDeleteArea()
    // {
    //     Vector3 mousePosition = GetMouseWorldPosition();
    //     foreach (Collider2D hit in Physics2D.OverlapPointAll(new Vector2(mousePosition.x, mousePosition.y)))
    //     {
    //         if (hit.CompareTag("DeleteTrackArea") && TrackLocked == false)
    //         {
    //             Debug.Log("Delete track area detected");

    //             if (this.isBought == true)
    //             {
    //                 GridManager.instance.TrackTiles.Remove(this);
    //                 GridManager.instance.Track.Remove(this);
    //                 ShopManager.instance.SellTrack(this);
    //                 Destroy(gameObject);
    //                 return true;
    //             }
    //         }
    //     }
    //     return false;
    // }

    private bool CheckTrackDeleteArea()
    {
        if (deleteAreaRect == null || TrackLocked) return false;

        Camera uiCam = (deleteAreaCanvas != null && deleteAreaCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            ? deleteAreaCanvas.worldCamera
            : null;

        if (RectTransformUtility.RectangleContainsScreenPoint(deleteAreaRect, Input.mousePosition, uiCam))
        {
            if (this.isBought)
            {
                GridManager.instance.TrackTiles.Remove(this);
                GridManager.instance.Track.Remove(this);
                ShopManager.instance.SellTrack(this);
                Destroy(gameObject);
                return true;
            }
        }

        return false;
    }

    private bool IsValidPlace(Vector3Int cellPosition)
    {
        if (!tilemap.HasTile(cellPosition))
        {
            return false;
        }

        Vector3 cellWorldPos = targetGrid.CellToWorld(cellPosition);
        cellWorldPos.x += targetGrid.cellSize.x / 2;
        cellWorldPos.y += targetGrid.cellSize.y / 2;

        Vector2 checkSize = new Vector2(targetGrid.cellSize.x * 0.8f, targetGrid.cellSize.y * 0.8f);
        Collider2D[] hits = Physics2D.OverlapBoxAll(cellWorldPos, checkSize, 0f);

        foreach (Collider2D hit in hits)
        {

            if (hit.transform == transform || hit.transform.IsChildOf(transform))
            {

                continue;
            }

            if (hit.CompareTag("TrainTrackPiece"))
            {
                return false;
            }
            else if (hit.CompareTag("Obstacle"))
            {

                /*if (type == TrackType.Bridge)
                {
                    return true;
                }
                else*/
                if (type == TrackType.Bomb) // && ShopManager.instance.playerDiesel >= this.dieselCost)
                {
                    animator.SetBool("BombExplosion", true);
                    AudioManager.instance.PlaySFX("BombExplosion");
                    ScoreManager.instance.SaveScoreLog(hit.gameObject);
                    Destroy(hit.gameObject);

                }
                else
                {
                    return false;
                }
            }
            else if (hit.CompareTag("FixObstacle"))
            {

                if (type == TrackType.Bridge)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (hit.CompareTag("Permanent"))
            {
                return false;
            }
            else if (hit.CompareTag("CollectableResource") || hit.CompareTag("CollectableResource2"))
            {                
                if (type == TrackType.Bomb) 
                {
                    return false;
                }
            }
        }

        return true;
    }

    /*public void StopAnimation()
    {
        Destroy(gameObject);
    }*/
}