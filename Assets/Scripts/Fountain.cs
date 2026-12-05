using UnityEngine;

public class Fountain : MonoBehaviour
{
  public float force = 10;
  void OnTriggerEnter2D(Collider2D collision)
  {
    collision.attachedRigidbody.AddForceY(force, ForceMode2D.Impulse);
  }
}