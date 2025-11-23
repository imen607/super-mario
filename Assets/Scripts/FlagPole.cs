using System.Collections;
using UnityEngine;

public class FlagPole : MonoBehaviour
{
    [Header("References")]
    public Transform flag;
    public Transform poleBottom;
    public Transform castle;
    public Transform castleEntrance;

    [Header("Settings")]
    public float speed = 6f;
    public int nextWorld = 1;
    public int nextStage = 1;

    private bool completed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (completed) return;

        if (other.CompareTag("Player") && other.TryGetComponent(out Player player))
        {
            completed = true;
            StartCoroutine(MoveTo(flag, poleBottom.position));
            StartCoroutine(LevelCompleteSequence(player));
        }
    }

    private IEnumerator LevelCompleteSequence(Player player)
    {
        player.movement.enabled = false;

        // Descendre le long du m�t
        yield return MoveTo(player.transform, poleBottom.position);

        // Petit pas � droite
        yield return MoveTo(player.transform, player.transform.position + Vector3.right);

        // Petit saut/descente
        yield return MoveTo(player.transform, player.transform.position + Vector3.right + Vector3.down);

        // Se d�placer vers l�entr�e du ch�teau
        yield return MoveTo(player.transform, castleEntrance.position);

        // Stopper la physique pour �viter les chutes
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true;
        }

        // Faire dispara�tre le joueur
        player.gameObject.SetActive(false);

        // Attendre et charger le prochain niveau
        yield return new WaitForSeconds(2f);
        GameManager.Instance.LoadLevel(nextWorld, nextStage);
    }

    private IEnumerator MoveTo(Transform subject, Vector3 position)
    {
        while (Vector3.Distance(subject.position, position) > 0.125f)
        {
            subject.position = Vector3.MoveTowards(subject.position, position, speed * Time.deltaTime);
            yield return null;
        }

        subject.position = position;
    }
}
