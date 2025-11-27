using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class CarController : MonoBehaviour
{
    [SerializeField] private List<AddInfo> addInfreq;
    [SerializeField] private float maxMotorTorque;
    [SerializeField] private float maxSteerAngle;
    [SerializeField] private GameObject[] trails;
    private int[] quantity = new int[4];
    [SerializeField] private GameObject[] items;
    [SerializeField] private TextMeshProUGUI[] itemsText;
    private float motor;
    private int score;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI RText;
    [SerializeField] private GameObject win;
    [SerializeField] private Vector3 playerPosition;
    [SerializeField] private Quaternion playerQuternion;
    private void Start()
    {
        PlayerPrefs.SetInt("solid", 0);
        Time.timeScale = 1f;
    }
    private void FixedUpdate()
    {
        if (Input.GetKeyUp(KeyCode.R))
        {
            transform.position = playerPosition;
            transform.rotation = playerQuternion;
        }
        motor = maxMotorTorque * Input.GetAxis("Vertical");
        float steer = maxSteerAngle * Input.GetAxis("Horizontal");
        
        foreach (AddInfo addInfo in addInfreq)
        {
            if (addInfo.steer)
            {
                addInfo.leftWheel.steerAngle = steer;
                addInfo.rightWheel.steerAngle = steer;
            }

            if (addInfo.motor)
            {
                addInfo.leftWheel.motorTorque = motor;
                addInfo.rightWheel.motorTorque = motor;
            }
            if (motor >= ((maxMotorTorque / 100) * 90))
            {
                trails[0].SetActive(true);
                trails[1].SetActive(true);
            }
            else
            {
                trails[0].SetActive(false);
                trails[1].SetActive(false);
            }
            UpdateWheelVisual(addInfo.leftWheel, addInfo.leftWheelVisual);
            UpdateWheelVisual(addInfo.rightWheel, addInfo.rightWheelVisual);
        }
    }

    private void UpdateWheelVisual(WheelCollider collider, Transform visual)
    {
        if (visual == null || collider == null) return;

        collider.GetWorldPose(out Vector3 position, out Quaternion rotation);
        visual.position = position;
        visual.rotation = rotation;
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (motor >= ((maxMotorTorque / 100) * 70) && collision.CompareTag("Zombie"))
        {
            
            score++;
            scoreText.text = score + "/100";
            Win();
            Enemy enemy = collision.GetComponent<Enemy>();
            enemy.Dead();
        }
        if (collision.CompareTag("Solid"))
        {
            items[0].SetActive(true);
            quantity[0] += 1;
            itemsText[0].text = quantity[0].ToString();
            Destroy(collision.gameObject);
        }
        if (collision.CompareTag("Solid-"))
        {
            items[1].SetActive(true);
            quantity[1] += 1;
            itemsText[1].text = quantity[1].ToString();
            Destroy(collision.gameObject);
        }
        if (collision.CompareTag("Kubik"))
        {
            items[2].SetActive(true);
            quantity[2] += 1;
            itemsText[2].text = quantity[2].ToString();
            Destroy(collision.gameObject);
        }
        if (collision.CompareTag("Monster"))
        {
            items[3].SetActive(true);
            quantity[3] += 1;
            itemsText[3].text = quantity[3].ToString();
            Destroy(collision.gameObject);
        }
        
    }
    public void Win()
    {
        if (score >= 100)
        {
        Time.timeScale = 0f;
        win.SetActive(true);
        }
    }
    public void SolidTrue()
    {
        quantity[0] -= 1;
        PlayerPrefs.SetInt("solid", 1);
        if (quantity[0] <= 0)
            items[0].SetActive(false);
        itemsText[0].text = quantity[0].ToString();
    }
    public void SolidFalse()
    {
        quantity[1] -= 1;
        PlayerPrefs.SetInt("solid", 0);
        if (quantity[1] <= 0)
            items[1].SetActive(false);
        itemsText[1].text = quantity[1].ToString();
    }
    public void ScorePlus()
    {
        quantity[2] -= 1;
        score += 10;
        scoreText.text = score + "/100";
        Win();
        if (quantity[2] <= 0)
        {
            items[2].SetActive(false);
        }
        itemsText[2].text = quantity[2].ToString();
    }
    public void EnergyPlus()
    {
        quantity[3] -= 1;
        if (maxMotorTorque < 200)
        {
            maxMotorTorque += 10;
        }
        if (quantity[3] <= 0)
            items[3].SetActive(false);
        itemsText[3].text = quantity[3].ToString();
    }
}

[System.Serializable]
public class AddInfo
{
    [Header("Colliders")]
    public WheelCollider leftWheel;
    public WheelCollider rightWheel;

    [Header("Visuals")]
    public Transform leftWheelVisual;
    public Transform rightWheelVisual;

    [Header("Settings")]
    public bool motor;
    public bool steer;
}