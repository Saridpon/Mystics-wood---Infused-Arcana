using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if(Input.GetKey(KeyCode.LeftArrow))
        {
            animator.SetFloat("ShootingX", -1f);
            animator.SetBool("isShooting", true);
        }else if(Input.GetKey(KeyCode.RightArrow))
        {
            animator.SetFloat("ShootingX", 1f);
            animator.SetBool("isShooting", true);

        }else if (Input.GetKey(KeyCode.UpArrow))
        {
            animator.SetFloat("ShootingY", 1f);
            animator.SetBool("isShooting", true);
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            animator.SetFloat("ShootingY", -1f);
            animator.SetBool("isShooting", true);
        }
        else
        {
            animator.SetFloat("ShootingX", 0f);
            animator.SetFloat("ShootingY", 0f);
            animator.SetBool("isShooting", false);
        }

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        animator.SetFloat("InputX", x);
        animator.SetFloat("InputY", y);

    }


}