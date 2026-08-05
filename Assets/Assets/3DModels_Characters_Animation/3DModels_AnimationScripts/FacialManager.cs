using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
public class FacialManager : MonoBehaviour
{
    private Animator _animator;

    [Header("Blink Settings")]
    [Tooltip("Minimum time in seconds between blinks during Idle/Walking")]
    public float minBlinkInterval = 2.0f;
    [Tooltip("Maximum time in seconds between blinks during Idle/Walking")]
    public float maxBlinkInterval = 5.0f;
    [Tooltip("How long the eyes stay closed during a blink")]
    public float blinkDuration = 0.2f;

    [Header("Body State Names (must match the Base Layer states exactly)")]
    [Tooltip("Exact name of the Locomotion state in the Base Layer.")]
    public string locomotionStateName = "Locomotion";
    [Tooltip("Exact name of the Attack state in the Base Layer.")]
    public string attackStateName = "Reddie_Rig|Reddie_Attack";
    [Tooltip("Exact name of the Damage state in the Base Layer.")]
    public string damageStateName = "Reddie_Rig|Reddie_Damage";

    private const int BodyLayer = 0; // Base Layer

    // Internal state tracking
    private Coroutine blinkCoroutine;
    private Coroutine attackCoroutine;

    private enum FaceCategory { None, Locomotion, Attack, Damage, Other }
    private FaceCategory _currentCategory = FaceCategory.None;

    // Hashes of the Base Layer state names, resolved once in Awake.
    private int _locomotionStateHash;
    private int _attackStateHash;
    private int _damageStateHash;

    // --------------------------------------------------------
    // Hashed Animator Parameters (Extracted from Characters_Animation.controller)
    // --------------------------------------------------------

    // Booleans
    private readonly int hashIsDamaged = Animator.StringToHash("IsDamaged");
    private readonly int hashIsDeath = Animator.StringToHash("IsDeath");

    // Facial Triggers
    private readonly int hashNeutral = Animator.StringToHash("Trg_Neutral");
    private readonly int hashNeutralBlink = Animator.StringToHash("Trg_Neutral_Blink");
    private readonly int hashNeutralDamaged = Animator.StringToHash("Trg_NeutralDamaged");
    private readonly int hashNeutralDamagedBlink = Animator.StringToHash("Trg_NeutralDamaged_Blink");

    private readonly int hashAttack1 = Animator.StringToHash("Trg_Attack");
    private readonly int hashAttack2 = Animator.StringToHash("Trg_Attack_2");

    private void Awake()
    {
        _animator = GetComponent<Animator>();

        _locomotionStateHash = Animator.StringToHash(locomotionStateName);
        _attackStateHash = Animator.StringToHash(attackStateName);
        _damageStateHash = Animator.StringToHash(damageStateName);
    }

    private void Start()
    {
        RestoreNeutralFace();
        blinkCoroutine = StartCoroutine(BlinkRoutine());
    }

    private void Update()
    {
        // Absolute Lock: once dead, this script stops evaluating anything, permanently.
        if (_animator.GetBool(hashIsDeath)) return;

        FaceCategory newCategory = ResolveBodyCategory();

        if (newCategory != _currentCategory)
        {
            OnCategoryChanged(newCategory);
            _currentCategory = newCategory;
        }
    }

    // ==========================================
    // SECTION 1: AUTOMATIC TRIGGER DETECTION
    // ==========================================

    /// <summary>
    /// Triggers cannot be read directly from the Animator (no public API exposes
    /// their armed/consumed status). Instead, this detects the *effect* of
    /// Trg_Character_Attack: the body entering the Attack state. Since that
    /// trigger is the only condition wired to this state, entering it is
    /// functionally equivalent to detecting the trigger firing — with zero
    /// extra setup in the Editor (no Tags required).
    /// If a transition is already underway, checks the destination state so the
    /// face reacts immediately instead of waiting out the crossfade duration.
    /// </summary>
    private FaceCategory ResolveBodyCategory()
    {
        if (_animator.IsInTransition(BodyLayer))
        {
            AnimatorStateInfo next = _animator.GetNextAnimatorStateInfo(BodyLayer);
            FaceCategory nextCategory = CategoryFromStateHash(next.shortNameHash);
            if (nextCategory != FaceCategory.Other) return nextCategory;
        }

        AnimatorStateInfo current = _animator.GetCurrentAnimatorStateInfo(BodyLayer);
        return CategoryFromStateHash(current.shortNameHash);
    }

    private FaceCategory CategoryFromStateHash(int stateHash)
    {
        if (stateHash == _attackStateHash) return FaceCategory.Attack;
        if (stateHash == _damageStateHash) return FaceCategory.Damage;
        if (stateHash == _locomotionStateHash) return FaceCategory.Locomotion;
        return FaceCategory.Other;
    }

    private void OnCategoryChanged(FaceCategory newCategory)
    {
        switch (newCategory)
        {
            case FaceCategory.Locomotion:
                StopAttackRoutine();
                RestoreNeutralFace();
                if (blinkCoroutine == null)
                {
                    blinkCoroutine = StartCoroutine(BlinkRoutine());
                }
                break;

            case FaceCategory.Attack:
                StopBlinkRoutine();
                StartAttackRoutine();
                break;

            case FaceCategory.Damage:
                // The Controller's own Any State transition (Trg_Character_Damage)
                // already switches the face to Anim_4_Characters_Damage on its own.
                // This script only needs to stay silent while it plays out.
                StopBlinkRoutine();
                StopAttackRoutine();
                break;

            case FaceCategory.Other:
            default:
                StopBlinkRoutine();
                StopAttackRoutine();
                break;
        }
    }

    // ==========================================
    // SECTION 2: COROUTINES (Time Management)
    // ==========================================

    /// <summary>
    /// Handles the blinking logic during Idle and Walking states automatically.
    /// </summary>
    private IEnumerator BlinkRoutine()
    {
        while (true)
        {
            if (_animator.GetBool(hashIsDeath)) yield break;

            float waitTime = Random.Range(minBlinkInterval, maxBlinkInterval);
            yield return new WaitForSeconds(waitTime);

            if (_currentCategory == FaceCategory.Locomotion && !_animator.GetBool(hashIsDeath))
            {
                bool isCurrentlyDamaged = _animator.GetBool(hashIsDamaged);

                _animator.ResetTrigger(hashNeutral);
                _animator.ResetTrigger(hashNeutralDamaged);

                _animator.SetTrigger(isCurrentlyDamaged ? hashNeutralDamagedBlink : hashNeutralBlink);

                yield return new WaitForSeconds(blinkDuration);

                if (_currentCategory == FaceCategory.Locomotion && !_animator.GetBool(hashIsDeath))
                {
                    RestoreNeutralFace();
                }
            }
        }
    }

    /// <summary>
    /// Handles the facial transitions for the attack sequence.
    /// Triggered automatically once Update() detects the body entered the Attack state.
    /// </summary>
    private IEnumerator AttackFacialRoutine()
    {
        _animator.ResetTrigger(hashNeutralBlink);
        _animator.ResetTrigger(hashNeutralDamagedBlink);
        _animator.ResetTrigger(hashNeutral);
        _animator.ResetTrigger(hashNeutralDamaged);

        // 0.00s -> First attack face (Anticipation)
        _animator.SetTrigger(hashAttack1);
        yield return new WaitForSeconds(0.15f);

        // 0.15s -> Second attack face (Effort)
        _animator.SetTrigger(hashAttack2);
        yield return new WaitForSeconds(0.15f);

        // 0.30s -> First attack face (Anticipation)
        _animator.SetTrigger(hashAttack1);
        yield return new WaitForSeconds(0.15f);

        // 0.45s -> Second attack face (Effort)
        _animator.SetTrigger(hashAttack2);
        yield return new WaitForSeconds(0.15f);

        attackCoroutine = null;

        // Deliberately does NOT force a neutral face here. Once the body's own
        // exit transition returns it to Locomotion, Update() detects the category
        // change next frame and restores the correct neutral face + resumes blinking.
    }

    // ==========================================
    // SECTION 3: ROUTINE HELPERS
    // ==========================================

    private void StartAttackRoutine()
    {
        if (_animator.GetBool(hashIsDeath)) return;

        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
        }

        attackCoroutine = StartCoroutine(AttackFacialRoutine());
    }

    private void StopAttackRoutine()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }
    }

    private void StopBlinkRoutine()
    {
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
    }

    // ==========================================
    // SECTION 4: UTILITY METHODS
    // ==========================================

    /// <summary>
    /// Evaluates the IsDamaged parameter and applies the correct resting face.
    /// </summary>
    private void RestoreNeutralFace()
    {
        if (_animator.GetBool(hashIsDeath)) return;

        _animator.ResetTrigger(hashNeutralBlink);
        _animator.ResetTrigger(hashNeutralDamagedBlink);

        if (_animator.GetBool(hashIsDamaged))
        {
            _animator.SetTrigger(hashNeutralDamaged);
        }
        else
        {
            _animator.SetTrigger(hashNeutral);
        }
    }
}