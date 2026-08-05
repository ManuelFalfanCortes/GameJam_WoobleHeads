using UnityEngine;

public class VFXManager : MonoBehaviour
{
    [Header("Particle Systems")]
    public ParticleSystem shoutAttack , damage , step1 , step2 , fall;

    // ==========================================
    // METODOS PARA ANIMATION EVENTS
    // ==========================================

    /// <summary>
    /// Esta funcion debe ser llamada exactamente por el Animation Event
    /// en el fotograma donde el personaje abre la boca para atacar.
    /// </summary>
    public void PlayShoutAttackVFX()
    {
        if (shoutAttack != null)
        {
            // Reinicia y reproduce el sistema de particulas
            shoutAttack.Stop();
            shoutAttack.Play();
        }
    }

    public void PlayDamageVFX()
    {
        if (damage != null)
        {
            // Reinicia y reproduce el sistema de particulas
            damage.Stop();
            damage.Play();
        }
    }

    public void PlayStep1VFX()
    {
        if (step1 != null)
        {
            // Reinicia y reproduce el sistema de particulas
            step1.Stop();
            step1.Play();
        }
    }

    public void PlayStep2VFX()
    {
        if (step2 != null)
        {
            // Reinicia y reproduce el sistema de particulas
            step2.Stop();
            step2.Play();
        }
    }

    public void PlayFallVFX()
    {
        if (fall != null)
        {
            // Reinicia y reproduce el sistema de particulas
            fall.Stop();
            fall.Play();
        }
    }
}