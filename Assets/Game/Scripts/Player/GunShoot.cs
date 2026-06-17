using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class GunShoot : MonoBehaviour
{
    public Bullet bullet;
    public LayerMask hitLayer;
    public float tapShootDelay = 0.1f;
    public float holdShootDelay = 0.2f;
    public int damage = 1;
    public int bulletCount = 4;
    public float reloadTime = 1f;

    public int CurBulletCount = 4;
    private bool isDelaing = false;
    private bool isReloading = false;
    [Space]
    public AudioSource shootAudioSource;
    public AudioSource reloadAudioSource;
    public AudioClip shootClip;
    public AudioClip reloadClip;
    public float pitchModfier = 0.2f;
    [Space]
    public Transform gunAxisTF;
    public Transform gunAxis2TF;
    public GunRotate gunRotate;
    public float reloadSpinSpeed = 10f;
    public float recoilAngle = 25f;
    public bool doSpin = false;
    [Space]
    public ParticleSystem shotParticles;
    public Light2D shootLight;
    public ParticleSystem reloadParticles;
    public Transform nunTransform;

    private float spinAngle = 0;
    private bool isAutoShooting = false;

    public static GunShoot instance;
    public int buffBulletCount = 0;
    public int buffDamage = 0;
    public float buffReload = 0;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        CurBulletCount = bulletCount + buffBulletCount;
    }

    private void Update()
    {
        if (doSpin)
        {
            spinAngle += reloadSpinSpeed * Time.deltaTime;
            gunAxis2TF.rotation = Quaternion.AngleAxis(spinAngle, Vector3.forward);
        }
        else
        {
            gunAxis2TF.localRotation = Quaternion.identity;
            spinAngle = 0;
        }

        if (isAutoShooting)
        {
            DoShoot(holdShootDelay);
        }
    }

    public void Shoot(InputAction.CallbackContext cntxt)
    {
        if (cntxt.canceled)
        {
            isAutoShooting = false;
            DoShoot(tapShootDelay);
        }
        else if (cntxt.performed)
        {
            isAutoShooting = true;
        }
    }

    public void DoShoot(float shotDelay)
    {
        if (Player.Instance.canAttack && !isReloading && !isDelaing)
        {
            Vector2 bulletSpawnPos = transform.position;

            if (Physics2D.Raycast(transform.position, Vector2.Normalize(gunAxisTF.position - transform.position), (gunAxisTF.position - transform.position).magnitude, hitLayer))
            {
                bulletSpawnPos = gunAxisTF.position;
            }

            Bullet newBullet = Instantiate(bullet, bulletSpawnPos, transform.parent.rotation, null);
            newBullet.Do(Camera.main.ScreenToWorldPoint(Mouse.current.position.value) - gunAxisTF.position, damage + buffDamage);

            PlaySound(shootAudioSource, shootClip, 0.05f);
            StartCoroutine(ShotEffects());

            CurBulletCount--;
            if (CurBulletCount <= 0)
            {
                StartCoroutine(Reload());
                return;
            }
            StartCoroutine(ShootDelay(shotDelay));
        }
    }

    private IEnumerator ShootDelay(float shootDelay)
    {
        isDelaing = true;

        float curRecoilAngle = recoilAngle;
        if (Mathf.Abs(gunRotate.angle) > 90f) curRecoilAngle = -curRecoilAngle;

        gunAxis2TF.DOLocalRotate(new Vector3(0,0,curRecoilAngle), 0f);
        gunAxis2TF.DOLocalRotate(Vector2.zero, shootDelay);

        yield return new WaitForSeconds(shootDelay);
        isDelaing = false;
    }

    private IEnumerator Reload()
    {
        isReloading = true;
        spinAngle = gunAxis2TF.rotation.z;
        doSpin = true;
        PlaySound(reloadAudioSource, reloadClip, 0.1f);

        reloadParticles.transform.position = transform.position;
        reloadParticles.Emit(bulletCount);

        yield return new WaitForSeconds(reloadTime + buffReload);

        doSpin = false;
        isReloading = false;
        CurBulletCount = bulletCount + buffBulletCount;
    }

    public void PlaySound(AudioSource audioSource, AudioClip audio, float volume)
    {
        audioSource.volume = volume;
        audioSource.pitch = 1f + Random.Range(-pitchModfier, pitchModfier);
        audioSource.PlayOneShot(audio);
    }

    public IEnumerator ShotEffects()
    {
        shotParticles.Play();
        shootLight.intensity = 10;
        yield return new WaitForSeconds(0.1f);
        shootLight.intensity = 0;
    }
}
