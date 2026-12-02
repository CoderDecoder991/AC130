using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// AC-130 Gunner System - Player operates 3 distinct weapons as the gunner.
/// The gunship auto-stabilizes at altitude. Designed for Mi Pad 8.
///
/// Weapon Systems:
/// - 105 mm Howitzer: Heavy artillery for bunkers/vehicles (slow fire, high damage)
/// - 40 mm Bofors Cannon: Light armor/fortifications (medium fire, medium damage) - AC-130H/U
/// - 30 mm GAU-23/A Chain Gun: Light vehicles/troops/point targets (rapid fire, low damage)
/// </summary>
public class AC130Controller : MonoBehaviour
{
    [Header("Gunship Stability Settings")]
    [Tooltip("Auto-hover altitude in meters - gunship holds this altitude")]
    public float hoverAltitude = 3000f;

    [Tooltip("Altitude correction speed - how fast gunship returns to hover altitude")]
    public float altitudeLerpSpeed = 12f;

    [Tooltip("Maximum roll/pitch angle stability correction (degrees per second)")]
    public float stabilitySpeed = 80f;

    // ==========================================
    // 1. 105 MM HOWITZER - Heavy Artillery
    // ==========================================
    [Header("105 mm Howitzer (Heavy Artillery)")]
    [Tooltip("105mm howitzer projectile prefab - for bunkers, hardened positions, vehicles")]
    public GameObject howitzer105Projectile;

    [Tooltip("Fire rate for 105mm howitzer (shots per second)")]
    public float howitzer105Rate = 0.5f; // ~1 round every 2 seconds

    [Tooltip("Explosion radius of 105mm shell")]
    public float howitzer105ExplosionRadius = 20f;

    [Tooltip("Damage multiplier for 105mm shells")]
    public float howitzer105DamageMultiplier = 5f;

    [Tooltip("Audio source for 105mm howitzer firing")]
    public AudioSource howitzer105Sound;

    // Firing state for 105mm howitzer
    private bool isFiringHowitzer105 = false;
    private float lastHowitzer105Shot;

    // ==========================================
    // 2. 40 MM BOFOURS CANNON - Light Armor
    // ==========================================
    [Header("40 mm Bofors Cannon (Light Armor)")]
    [Tooltip("40mm Bofors projectile prefab - for light armor, fortifications, AC-130H/U models")]
    public GameObject bofors40Projectile;

    [Tooltip("Fire rate for 40mm Bofors (shots per second)")]
    public float bofors40Rate = 2f; // ~2 rounds per second

    [Tooltip("Explosion radius of 40mm shell")]
    public float bofors40ExplosionRadius = 10f;

    [Tooltip("Damage multiplier for 40mm shells")]
    public float bofors40DamageMultiplier = 2f;

    [Tooltip("Audio source for 40mm Bofors firing")]
    public AudioSource bofors40Sound;

    // Firing state for 40mm Bofors
    private bool isFiringBofors40 = false;
    private float lastBofors40Shot;

    // ==========================================
    // 3. 30 MM GAU-23/A CHAIN GUN - Light Targets
    // ==========================================
    [Header("30 mm GAU-23/A Chain Gun (Light Targets)")]
    [Tooltip("30mm GAU-23/A chain gun projectile - for light vehicles, troops, point targets")]
    public GameObject chainGun30Projectile;

    [Tooltip("Fire rate for 30mm chain gun (shots per second) - rapid fire")]
    public float chainGun30Rate = 20f; // ~20 rounds per second

    [Tooltip("Explosion radius of 30mm rounds")]
    public float chainGun30ExplosionRadius = 5f;

    [Tooltip("Damage multiplier for 30mm rounds")]
    public float chainGun30DamageMultiplier = 1f;

    [Tooltip("Audio source for 30mm chain gun firing")]
    public AudioSource chainGun30Sound;

    // Firing state for 30mm chain gun
    private bool isFiringChainGun30 = false;
    private float lastChainGun30Shot;

    // ==========================================
    // AUDIO
    // ==========================================
    [Header("Audio Sources")]
    public AudioSource engineLoopSound;

    // Internal state tracking
    private float currentAltitude;
    private float targetAltitude;
    private float timer;
    private bool isEngineRunning = true;

    // Cached components
    private Rigidbody rigidbody;

    void Awake()
    {
        // Get or add Rigidbody for physics stabilization (not for player movement)
        rigidbody = GetComponent<Rigidbody>();
        if (rigidbody != null)
        {
            // Keep the gunship stable - minimal gravity influence, freeze rotations
            rigidbody.useGravity = true;
            rigidbody.freezeRotation = true;
            rigidbody.mass = 500f; // Realistic mass for AC-130
        }

        // Initialize altitude
        currentAltitude = transform.position.y;
        targetAltitude = hoverAltitude;

        // Start engine sound
        if (engineLoopSound != null)
        {
            engineLoopSound.loop = true;
            engineLoopSound.Play();
        }

        // Initialize firing timers
        lastHowitzer105Shot = -999f; // Allow immediate first shot
        lastBofors40Shot = -999f;
        lastChainGun30Shot = -999f;

        Debug.Log("AC-130 Gunner System initialized - Player operates 3 weapons");
        Debug.Log("  - Gunship auto-hovers at configured altitude");
        Debug.Log("  - Weapon 1: 105mm Howitzer (heavy, slow)");
        Debug.Log("  - Weapon 2: 40mm Bofors (medium, rapid)");
        Debug.Log("  - Weapon 3: 30mm Chain Gun (light, rapid-fire)");
        Debug.Log("  - Movement: Automatic/stabilized");
    }

    void FixedUpdate()
    {
        // Auto-stabilize altitude - gunship holds hover altitude automatically
        currentAltitude = Mathf.Lerp(currentAltitude, targetAltitude, altitudeLerpSpeed * Time.fixedDeltaTime);
        transform.position = new Vector3(transform.position.x, currentAltitude, transform.position.z);

        // Clamp to safe altitude range
        currentAltitude = transform.position.y;
        currentAltitude = Mathf.Clamp(currentAltitude, 1000f, 5000f);
        targetAltitude = currentAltitude; // Prevent lerping away

        // Keep rotation stable - no player input for movement
        if (rigidbody != null)
        {
            // Already frozen in Awake, but ensure stability
            rigidbody.velocity = Vector3.Lerp(rigidbody.velocity, Vector3.zero, 0.1f * Time.fixedDeltaTime);
        }
    }

    void Update()
    {
        // Handle ALL firing inputs - player is the gunner
        HandleFiring();

        // Update timer for reference (not necessarily missile lock-on since we have 3 weapons)
        timer += Time.deltaTime;
    }

    /// <summary>
    /// Player controls 3 weapons only - no movement input
    /// </summary>
    void HandleFiring()
    {
        // ==========================================
        // WEAPON 1: 105 mm HOWITZER (Heavy Artillery)
        // ==========================================
        // Fire1 button - Press for single shot (hold not needed, slow fire rate)
        if (InputSystem.actions.FindAction("FireHowitzer105").WasPressedThisFrame())
        {
            FireHowitzer105();
        }

        // ==========================================
        // WEAPON 2: 40 mm BOFOURS CANNON (Light Armor)
        // ==========================================
        // Fire2 button - Press for single shot
        if (InputSystem.actions.FindAction("FireBofors40").WasPressedThisFrame())
        {
            FireBofors40();
        }

        // ==========================================
        // WEAPON 3: 30 mm GAU-23/A CHAIN GUN (Light Targets)
        // ==========================================
        // Fire3 button - Hold for continuous fire, or tap for single rounds
        if (InputSystem.actions.FindAction("FireChainGun30").WasPressedThisFrame())
        {
            // Toggle fire state for chain gun
            isFiringChainGun30 = !isFiringChainGun30;
        }

        if (isFiringChainGun30)
        {
            FireChainGun30();
        }
    }

    /// <summary>
    /// Fire the 105 mm Howitzer - Heavy artillery cannon
    /// For: Bunkers, hardened positions, vehicles, concrete structures
    /// Rate: ~1 round every 2 seconds (0.5 shots/sec)
    /// Explosion: Large radius, high damage
    /// </summary>
    void FireHowitzer105()
    {
        if (Time.time >= lastHowitzer105Shot + (1f / howitzer105Rate))
        {
            lastHowitzer105Shot = Time.time;
            if (howitzer105Projectile != null)
            {
                // Instantiate 105mm howitzer projectile
                GameObject shell = Instantiate(howitzer105Projectile,
                    transform.position + transform.forward * 100f,
                    transform.rotation);

                // Add explosion effect on impact (will be handled by projectile script)
                // The 105mm shell has a large blast radius

                if (howitzer105Sound != null)
                {
                    howitzer105Sound.Play();
                }

                Debug.Log("105mm Howitzer fired - Heavy artillery strike at bunkers/vehicles");
            }
        }
    }

    /// <summary>
    /// Fire the 40 mm Bofors Cannon - Light armor and fortifications
    /// For: Light armor, fortifications, AC-130H/U models, soft targets
    /// Rate: ~2 rounds per second (2 shots/sec)
    /// Explosion: Medium radius, moderate damage
    /// </summary>
    void FireBofors40()
    {
        if (Time.time >= lastBofors40Shot + (1f / bofors40Rate))
        {
            lastBofors40Shot = Time.time;
            if (bofors40Projectile != null)
            {
                // Instantiate 40mm Bofors projectile
                GameObject shell = Instantiate(bofors40Projectile,
                    transform.position + transform.forward * 80f,
                    transform.rotation);

                // 40mm shells are effective against light armor and fortifications

                if (bofors40Sound != null)
                {
                    bofors40Sound.Play();
                }

                Debug.Log("40mm Bofors fired - Light armor and fortifications engaged");
            }
        }
    }

    /// <summary>
    /// Fire the 30 mm GAU-23/A Chain Gun - Light vehicles and troops
    /// For: Light vehicles, infantry, point targets, soft skin vehicles
    /// Rate: ~20 rounds per second (rapid automatic fire)
    /// Characteristics: Automatic cannon, high rate of fire, accurate on point targets
    /// </summary>
    void FireChainGun30()
    {
        if (Time.time >= lastChainGun30Shot + (1f / chainGun30Rate))
        {
            lastChainGun30Shot = Time.time;
            if (chainGun30Projectile != null)
            {
                // Instantiate 30mm chain gun projectile
                // Fire from slightly forward of the gunship position
                GameObject round = Instantiate(chainGun30Projectile,
                    transform.position + transform.forward * 30f,
                    transform.rotation);

                // 30mm rounds are effective against light vehicles and troops
                // High rate of fire makes it excellent for suppressing targets

                if (chainGun30Sound != null)
                {
                    chainGun30Sound.Play();
                }

                // Debug every 10 rounds to avoid log spam
                /*if (Random.value < 0.1f)
                {
                    Debug.Log("30mm Chain Gun firing - Light vehicles/troops engaged");
                }*/
            }
        }
    }

    /// <summary>
    /// Auto-stabilize altitude - gunship holds hover altitude
    /// </summary>
    void StabilizeAltitude()
    {
        currentAltitude = Mathf.Lerp(currentAltitude, targetAltitude, altitudeLerpSpeed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, currentAltitude, transform.position.z);
        currentAltitude = Mathf.Clamp(currentAltitude, 1000f, 5000f);
    }

    /// <summary>
    /// Set target altitude (called by mission script if needed)
    /// </summary>
    public void SetTargetAltitude(float altitude)
    {
        targetAltitude = Mathf.Clamp(altitude, 1000f, 5000f);
    }

    /// <summary>
    /// Get current altitude - for mission objectives, etc.
    /// </summary>
    public float GetCurrentAltitude()
    {
        return currentAltitude;
    }

    /// <summary>
    /// Toggle chain gun fire state (30mm)
    /// </summary>
    public void ToggleChainGun30()
    {
        isFiringChainGun30 = !isFiringChainGun30;
    }

    /// <summary>
    /// Check if 30mm chain gun is currently firing
    /// </summary>
    public bool IsFiringChainGun30()
    {
        return isFiringChainGun30;
    }

    /// <summary>
    /// Get current weapon status
    /// </summary>
    public string GetWeaponStatus()
    {
        return $"ALT: {Mathf.Round(currentAltitude)}m\n" +
               $"105mm: {(((lastHowitzer105Shot > 0) ? Time.time - lastHowitzer105Shot : 0f):F1)}s ago\n" +
               $"40mm: {(((lastBofors40Shot > 0) ? Time.time - lastBofors40Shot : 0f):F1)}s ago\n" +
               $"30mm: {(((lastChainGun30Shot > 0) ? Time.time - lastChainGun30Shot : 0f):F1)}s ago";
    }
}