using UnityEngine;

public class FireBullet : MonoBehaviour
{
	private PlayerStats playerStats;
public GameObject playerBulletPrefab;
	public Transform shotpointTransform;
    public Transform pivotTransform;
	//public float fireRate;
	public float rightOrUp;
	public float leftOrDown;
	public float diagonalFire;

	public Rigidbody rb;
	public float playerX;
	public float playerY;
	//public float bulletSpeed;
	//public float bulletRange;
	public Transform playerBulletTransform;

	float pbx;
	float pby;
	float nextFire;

	// Use this for initialization
	PlayerInventory inventory;
    float nextWall;

    bool Owns(ItemData.Effect effect) =>
        inventory && inventory.items.Exists(item => item && item.effect == effect);

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Space) || Time.timeScale == 0 || RoomTransition.InProgress ||
            Time.time < nextWall || !Owns(ItemData.Effect.HellfireSeal)) return;

        Vector3 aim = Input.GetKey(KeyCode.DownArrow) ? Vector3.back :
            Input.GetKey(KeyCode.LeftArrow) ? Vector3.left :
            Input.GetKey(KeyCode.RightArrow) ? Vector3.right :
            Input.GetKey(KeyCode.UpArrow) ? Vector3.forward : -pivotTransform.forward;
        aim.y = 0;
        FireWall.Cast(transform.position, aim.normalized, playerStats.Damage, playerBulletPrefab);
        nextWall = Time.time + 10f;
    }

    void Start ()
	{
		inventory = GetComponent<PlayerInventory>();
        playerStats = GetComponent<PlayerStats>();
		rb = GetComponent<Rigidbody> ();

	}

	//void Update()
	//{
	//	fireUpRight();
	//	fireUpLeft();
	//	fireDownRight();
	//	fireDownLeft();
	//}

	void FixedUpdate()
	{
        if (RoomTransition.InProgress) return;
		//fireUpRight();
		fireUpLeft();
		fireDownRight();
		fireDownLeft();

	}

	void CreatePlayerBullet(float velocityX, float velocityY)
	{
		GameObject bullet = Instantiate(
			playerBulletPrefab,
			shotpointTransform.position,
			Quaternion.identity
		);

		BulletShotMovement bulletMovement =
			bullet.GetComponent<BulletShotMovement>();

		bulletMovement.Initialize(velocityX, velocityY, playerStats.Damage, playerStats.BulletLifetime, Owns(ItemData.Effect.ChargeBulletTattoo));
	}

	void fireDownLeft()
	{
		 if (Input.GetKey(KeyCode.DownArrow))
		{
			pivotTransform.localEulerAngles = new Vector3(0, 0, 0);
		}
		else if (Input.GetKey(KeyCode.LeftArrow))
		{
			pivotTransform.localEulerAngles = new Vector3(0, 90, 0);
		}

		 if (Input.GetKey(KeyCode.DownArrow) && Time.time > nextFire)
		{
			nextFire = Time.time + playerStats.ShotCooldown;
			pbx = 0;
			pby = leftOrDown * playerStats.BulletSpeed;

			CreatePlayerBullet(
				pbx + rb.linearVelocity.x,
				pby + rb.linearVelocity.z
			);
		}
		else if (Input.GetKey(KeyCode.LeftArrow) && Time.time > nextFire)
		{
			nextFire = Time.time + playerStats.ShotCooldown;
			pbx = leftOrDown * playerStats.BulletSpeed;
			pby = 0;

			CreatePlayerBullet(
				pbx + rb.linearVelocity.x,
				pby + rb.linearVelocity.z
			);
		}
		
	}



	void fireUpLeft()
	{
		if (Input.GetKey(KeyCode.UpArrow))
		{
			pivotTransform.localEulerAngles = new Vector3(0, -180, 0);
		}
		if (Input.GetKey(KeyCode.UpArrow) && Time.time > nextFire)
		{
			nextFire = Time.time + playerStats.ShotCooldown;
			pbx = 0;
			pby = rightOrUp * playerStats.BulletSpeed;

			CreatePlayerBullet(
				pbx + rb.linearVelocity.x,
				pby + rb.linearVelocity.z
			);
		}
		
	}

	void fireDownRight()
	{
		if (Input.GetKey(KeyCode.RightArrow))
		{
			pivotTransform.localEulerAngles = new Vector3(0, -90, 0);
		}

		if (Input.GetKey(KeyCode.RightArrow) && Time.time > nextFire)
		{
			nextFire = Time.time + playerStats.ShotCooldown;
			pbx = rightOrUp * playerStats.BulletSpeed;
			pby = 0;

			CreatePlayerBullet(
				pbx + rb.linearVelocity.x,
				pby + rb.linearVelocity.z
			);
		}

	}

}

