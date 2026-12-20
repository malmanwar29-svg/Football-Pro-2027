using UnityEngine;

/// <summary>
/// Editor/runtime diagnostic helper. Attach to a player prefab to check whether
/// it has a skinned mesh and a Humanoid Animator suitable for football animations.
/// It does not create a rig or animations.
/// </summary>
public class FootballPlayerRigValidatorV18 : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private bool checkOnStart = true;

    private void Start()
    {
        if (checkOnStart) ValidatePlayer();
    }

    [ContextMenu("Validate Player Rig")]
    public void ValidatePlayer()
    {
        if (!animator) animator = GetComponentInChildren<Animator>();

        SkinnedMeshRenderer[] skinnedMeshes = GetComponentsInChildren<SkinnedMeshRenderer>(true);
        bool hasSkinnedMesh = skinnedMeshes.Length > 0;
        bool hasAnimator = animator != null;
        bool isHumanoid = hasAnimator && animator.isHuman && animator.avatar != null && animator.avatar.isValid;

        Debug.Log($"[Player Rig Check] {name}: Skinned meshes = {skinnedMeshes.Length}, Animator = {hasAnimator}, Humanoid = {isHumanoid}", this);

        if (!hasSkinnedMesh)
            Debug.LogWarning("Player model has no SkinnedMeshRenderer. It may be a static model without a deformable skeleton.", this);

        if (!hasAnimator)
            Debug.LogWarning("No Animator found. Add an Animator and assign a valid Avatar.", this);
        else if (!isHumanoid)
            Debug.LogWarning("Animator is not using a valid Humanoid Avatar. Configure the model Rig as Humanoid in the model import settings.", this);

        if (hasSkinnedMesh && isHumanoid)
            Debug.Log("[Player Rig Check] Model is ready for Humanoid animation clips. Assign actual run, idle, pass and shoot clips in an Animator Controller.", this);
    }
}
