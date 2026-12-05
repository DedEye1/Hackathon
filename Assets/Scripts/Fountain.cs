using UnityEngine;

public class Fountain : MonoBehaviour
{
  public float force = 10;

  private void OnTriggerEnter2D(Collider2D collision)
  {
    Rigidbody2D body = collision.attachedRigidbody;
    if (body == null)
      return;

    body.AddForceY(force, ForceMode2D.Impulse);
    if (body.TryGetComponent(out Movement movement))
        {
            movement.NotifyExternalLaunch();
            movement.SetControlsLocked(false);
        }
  }
}
