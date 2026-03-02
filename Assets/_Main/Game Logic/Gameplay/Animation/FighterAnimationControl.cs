using QueChimbaGames.PoliticalFighter.Base;
using UnityEngine;

namespace QueChimbaGames.PoliticalFighter.Animation
{
    [RequireComponent(typeof(FighterBase))]
    public class FighterAnimationControl : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private Animator m_Animator;

        private FighterBase Fighter;

        //Animation Hashes
        private int SpeedHash = Animator.StringToHash("Speed");
        private int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private int JumpHash = Animator.StringToHash("Jump");
        private int CrouchHash = Animator.StringToHash("Crouch");
        private int DownDashHash = Animator.StringToHash("DownDash");
        private int DeathHash = Animator.StringToHash("Death");

        private void Awake()
        {
            GetComponents();
        }

        private void OnEnable()
        {
            ListenEvents();
        }

        private void OnDisable()
        {
            RemoveEvents();
        }

        private void Update()
        {
            m_Animator.SetFloat(SpeedHash, Fighter.GetVelocity().x);
            m_Animator.SetBool(IsGroundedHash, Fighter.IsGrounded);
        }

        private void RemoveEvents()
        {
            Fighter.OnJump.RemoveListener(Fighter_OnJump);
            Fighter.OnCrouchStart.RemoveListener(Fighter_OnCrouch);
            Fighter.OnCrouchEnd.RemoveListener(Fighter_OnCrouch);
            Fighter.OnDashDown.RemoveListener(Fighter_OnDashDown);
        }

        private void ListenEvents()
        {
            Fighter.OnJump.AddListener(Fighter_OnJump);
            Fighter.OnCrouchStart.AddListener(Fighter_OnCrouch);
            Fighter.OnCrouchEnd.AddListener(Fighter_OnCrouch);
            Fighter.OnDashDown.AddListener(Fighter_OnDashDown);
        }

        private void Fighter_OnDashDown()
        {
            m_Animator.SetTrigger(DownDashHash);
        }

        private void Fighter_OnCrouch()
        {
            m_Animator.SetBool(CrouchHash, Fighter.IsCrouching);
        }

        private void Fighter_OnJump()
        {
            m_Animator.SetTrigger(JumpHash);
        }

        private void GetComponents()
        {
            Fighter = GetComponent<FighterBase>();
            if (m_Animator == null) m_Animator = GetComponent<Animator>();
        }
    }
}