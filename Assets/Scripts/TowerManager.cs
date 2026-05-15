using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class TowerManager : Singleton<TowerManager> {
    public TowerButton towerButtonPressed { get; set; }
    private SpriteRenderer spriteRenderer;
    private List<Tower> TowerList = new List<Tower>();
    private List<Collider2D> BuildList = new List<Collider2D>();
    private Collider2D buildTile;
    public UnityEngine.UI.Text moneyLable;
	// Use this for initialization
	void Start () {
        spriteRenderer = GetComponent<SpriteRenderer>();
        buildTile = GetComponent<Collider2D>();
        spriteRenderer.enabled = false;
	}
	
	// Update is called once per frame
	void Update () {
		if (Input.GetMouseButtonDown(0))
        {
            //worldPoint is the position of the mouse click.
            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            /* Ray Cast involves intersecting a ray with the object in an environment.
             * The ray cast tells you what objects in the environment the ray runs into.
             * and may return additional information as well, such as intersection point
             */
            //Finding the worldPoint of where we click, from Vector2.zero (which is buttom left corner)
            RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);

            if (hit.collider != null && hit.collider.CompareTag("buildSite"))
            {
                if (towerButtonPressed != null && GameManager.Instance.TotalMoney >= towerButtonPressed.TowerPrice)
                {
                    buildTile = hit.collider;
                    buildTile.tag = "buildSiteFull";
                    RegisterBuildSite(buildTile);
                    placeTower(hit);
                }
            }
        }

        //When we have a sprite enabled, have it follow the mouse (I.E - Placing a Tower)
        if (spriteRenderer.enabled)
        {
            followMouse();
        }
    }

    public void RegisterBuildSite(Collider2D buildTag)
    {
        BuildList.Add(buildTag);
    }

    public void RegisterTower(Tower tower)
    {
        TowerList.Add(tower);
    }

    public void RenameTagsBuildSites()
    {
        foreach(Collider2D buildTag in BuildList)
        {
            buildTag.tag = "buildSite";
        }
        BuildList.Clear();
    }

    public void DestroyAllTower()
    {
        foreach(Tower tower in TowerList)
        {
            Destroy(tower.gameObject);
        }
        TowerList.Clear();
    }
    public void placeTower(RaycastHit2D hit)
    {
        if (towerButtonPressed == null || towerButtonPressed.TowerObject == null)
            return;

        int price = towerButtonPressed.TowerPrice;
        if (GameManager.Instance == null || GameManager.Instance.TotalMoney < price)
            return;

        Tower towerSource = towerButtonPressed.TowerObject;
        GameObject newTowerObj = Instantiate(towerSource.gameObject, hit.transform.position, Quaternion.identity);
        Tower tower = newTowerObj.GetComponent<Tower>();
        if (tower != null)
            RegisterTower(tower);

        GameManager.Instance.SubtractMoney(price);
        disableDragSprite();
        towerButtonPressed = null;
    }


    public void buyTower(int price)
    {
        GameManager.Instance.SubtractMoney(price);

    }
    public void selectedTower(TowerButton towerSelected)
    {
        if(towerSelected.TowerPrice <= GameManager.Instance.TotalMoney)
        {
            towerButtonPressed = towerSelected;
            enableDragSprite(towerSelected.DragSprite);
        }
    }

    public void followMouse()
    {
        transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector2(transform.position.x, transform.position.y);
    }

    public void enableDragSprite(Sprite sprite)
    {
        spriteRenderer.enabled = true;
        spriteRenderer.sprite = sprite; //Set sprite to the one we passed in the parameter
        spriteRenderer.sortingOrder = 10;
    }
    public void disableDragSprite()
    {
        spriteRenderer.enabled = false;
    }
}
