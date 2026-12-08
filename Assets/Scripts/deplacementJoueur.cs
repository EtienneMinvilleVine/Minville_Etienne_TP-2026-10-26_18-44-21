using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;

public class deplacementJoueur : MonoBehaviour
{
    [SerializeField]
    float vitesseDeplacement;

    [SerializeField]
    float vitesseRotation = 100f;

    [SerializeField]
    float gravite;

    [SerializeField]
    float decelerationSpeciale;

    [SerializeField]
    float hauteurSaut;

    [SerializeField]
    float minuterieCoyote = 1f;

    [SerializeField]
    float dureeMaxSautCoyote = 1f;

    Vector3 vitesseDeplacementGeneral;

    Vector3 vitesseDeplacementVertical;

    Vector3 vitesseDeplacementSpecial;

    [SerializeField]
    Vector3 positionPerso;

    [SerializeField]
    GameObject main;

    [SerializeField]
    GameObject porteFin;

    [SerializeField]
    GameObject porteCarte;

    CharacterController characterController;
    Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        EnregistrerCheckPoint();
    }

    void EnregistrerCheckPoint()
    {
        positionPerso = transform.position;
    }

    void ReplacerJoueur()
    {
        Debug.Log("ici");
        characterController.enabled = false;
        transform.position = positionPerso;
        characterController.enabled = true;
    }

    void OnTriggerEnter(Collider collision)
    {
        if (collision.tag == "checkpoint")
        {
            EnregistrerCheckPoint();
            collision.gameObject.SetActive(false);
        }

        if (collision.tag == "derniercheckpoint")
        {
            EnregistrerCheckPoint();
            collision.gameObject.SetActive(false);
            //logique pour la fin
            //porteFin.SetActive(false);
        }
        if (collision.tag == "finJeu")
        {
            SceneManager.LoadScene("FinJeu");
        }

        if (collision.tag == "zoneMort")
        {
            Debug.Log("ici");
            ReplacerJoueur();
        }
        if (collision.tag == "carte")
        {
            collision.transform.parent = main.transform;
            collision.transform.localPosition = Vector3.zero;
            Destroy(porteCarte);
        }
    }

    public Vector3 CalculerDeplacementGeneral(Vector2 joueurInput)
    {
        vitesseDeplacementGeneral = transform.forward * joueurInput.y * vitesseDeplacement;
        return vitesseDeplacementGeneral;
    }

    public Vector3 CalculerDeplacementVertical()
    {
        if (characterController.isGrounded && vitesseDeplacementVertical.y < 0)
        {
            vitesseDeplacementVertical.y = -2f;
        }
        else
        {
            vitesseDeplacementVertical.y += gravite * Time.deltaTime;
        }

        return vitesseDeplacementVertical;
    }

    public Vector3 CalculerDeplacementSpecial()
    {
        vitesseDeplacementSpecial = Vector3.MoveTowards(
            vitesseDeplacementSpecial,
            Vector3.zero,
            decelerationSpeciale * Time.deltaTime
        );
        return vitesseDeplacementSpecial;
    }

    public void Sauter()
    {
        if (characterController.isGrounded || minuterieCoyote > 0)
        {
            vitesseDeplacementVertical.y = Mathf.Sqrt(hauteurSaut * -2f * gravite);
            minuterieCoyote = 0;
            transform.SetParent(null);
        }
    }

    public void Dash()
    {
        vitesseDeplacementSpecial = transform.forward * 5;
    }

    public void AppliquerForceSpeciale(Vector3 direction, float force)
    {
        vitesseDeplacementSpecial += direction * force;
    }

    public void MettreAJourDeplacement(Vector3 direction)
    {
        characterController.Move(direction * Time.deltaTime);
        animator.SetFloat("vitesse", characterController.velocity.magnitude);
    }

    public void MettreAJourRotation(float directionLaterale)
    {
        transform.Rotate(Vector3.up * directionLaterale * vitesseRotation * Time.deltaTime);
    }

    // Update is called once per frame
    void Update()
    {
        if (characterController.isGrounded)
        {
            minuterieCoyote = dureeMaxSautCoyote;
            // if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 0.1f))
            // {
            //     if (hit.collider.gameObject.tag == "plateforme")
            //     {
            //         transform.SetParent(hit.collider.transform);
                    

                  
            //     }   
            // }
        }
        else
        {
            minuterieCoyote -= Time.deltaTime;
        }

        minuterieCoyote = Mathf.Clamp(minuterieCoyote, 0, dureeMaxSautCoyote);
    }
}
