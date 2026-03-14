using TMPro;
using UnityEngine;

public class WeaponScript : MonoBehaviour
{
    public bool isShooting, readyToShoot;
    bool allowReset = true;
    
    [Header("Shooting Settings")]
    public float shootingDelay = 0.5f; 
    public float timeBetweenShots = 0.1f; 

    public int bulletsPerBurst = 3;
    private int burstBulletsLeft;

    public float spreadIntensity;

    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public Transform bulletSpawn;
    public float bulletVelocity = 30f;
    public float bulletPrefabLifetime = 3f;

    public GameObject muzzleEffect;
    private Animator animator;

    [Header("Reloading & Ammo")]
    public float reloadTime;
    public int magazineSize, bulletLefts;
    public bool isReloading; // Sudah diperbaiki typo-nya 

    public enum ShootingMode
    {
        Single,
        Burst,
        Auto
    }

    public ShootingMode currentShootingMode;

    private void Awake()
    {
        readyToShoot = true;
        burstBulletsLeft = bulletsPerBurst;
        animator = GetComponent<Animator>();
        
        // PERBAIKAN 2: Samakan nama variabelnya
        bulletLefts = magazineSize; 
    }

    void Update()
    {
        // PENJAGA GERBANG: Jika game belum mulai, jangan jalankan deteksi tembakan!
        if (AimLabManager.Instance != null && !AimLabManager.Instance.isGameActive)
        {
            return; 
        }

        if (currentShootingMode == ShootingMode.Auto)
        {
            isShooting = Input.GetKey(KeyCode.Mouse0);
        }
        else 
        {
            isShooting = Input.GetKeyDown(KeyCode.Mouse0);
        }
        
        if (bulletLefts == 0 && isShooting)
        {
            SoundManager.Instance.emptyMagSoundM1911.Play();
        }

        if (currentShootingMode == ShootingMode.Auto)
        {
            isShooting = Input.GetKey(KeyCode.Mouse0);
        }
        else 
        {
            isShooting = Input.GetKeyDown(KeyCode.Mouse0);
        }

        // Tombol Reload Manual (R)
        if (Input.GetKeyDown(KeyCode.R) && bulletLefts < magazineSize && !isReloading)
        {
            Reload();
        }

        // Auto Reload jika peluru habis tapi pemain mau menembak
        if (readyToShoot && !isShooting && !isReloading && bulletLefts <= 0)
        {
            Reload();
        }

        // PERBAIKAN 3: Cek apakah peluru masih ada dan tidak sedang reload
        if (readyToShoot && isShooting && !isReloading && bulletLefts > 0)
        {
            burstBulletsLeft = bulletsPerBurst;
            FireWeapon();
        }

        // Update UI Peluru
        if (AmmoManager.Instance.ammoDisplay != null)
        {
            // Menampilkan jumlah peluru saat ini / total kapasitas magazine
            AmmoManager.Instance.ammoDisplay.text = $"{bulletLefts}/{magazineSize}"; 
        }
    }

    private void FireWeapon()
    {
        bulletLefts--;
        
        // Memutar efek asap/api dari moncong senjata
        if(muzzleEffect != null)
            muzzleEffect.GetComponent<ParticleSystem>().Play();
            
        // Memutar animasi recoil
        if(animator != null)
            animator.SetTrigger("RECOIL");

        // Memutar suara (Pastikan SoundManager kamu sudah aktif di scene)
        if(SoundManager.Instance != null)
            SoundManager.Instance.shootingSoundM1911.Play();

        readyToShoot = false;
        
        Vector3 shootingDirection = CalculateDirectionAndSpread().normalized;
        
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawn.position, bulletSpawn.rotation);
        bullet.transform.forward = shootingDirection;

        bullet.GetComponent<Rigidbody>().AddForce(shootingDirection * bulletVelocity, ForceMode.Impulse);
        
        Destroy(bullet, bulletPrefabLifetime);

        if (allowReset)
        {
            Invoke("ResetShot", shootingDelay);
            allowReset = false;
        }

        // Logika Burst
        if (currentShootingMode == ShootingMode.Burst && burstBulletsLeft > 1)
        {
            burstBulletsLeft--;
            Invoke("FireWeapon", timeBetweenShots); 
        }
    }

    private void Reload()
    {
        SoundManager.Instance.reloadingSoundM1911.Play();
        isReloading = true;
        Invoke("ReloadCompleted", reloadTime);
    }

    private void ReloadCompleted()
    {
        bulletLefts = magazineSize;
        isReloading = false;
    }

    private void ResetShot()
    {
        readyToShoot = true;
        allowReset = true;
    }

    public Vector3 CalculateDirectionAndSpread()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;
        Vector3 targetPoint;

        if (Physics.Raycast(ray, out hit))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = ray.GetPoint(100);
        }

        float x = Random.Range(-spreadIntensity, spreadIntensity);
        float y = Random.Range(-spreadIntensity, spreadIntensity);
        
        targetPoint += Camera.main.transform.right * x + Camera.main.transform.up * y;

        Vector3 direction = targetPoint - bulletSpawn.position;

        return direction;
    }
}