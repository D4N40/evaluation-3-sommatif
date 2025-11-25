using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using extOSC;


public class Player : MonoBehaviour
{
    // Assign your bullet prefab in the Inspector
    public GameObject bulletPrefab;

    // Point where the bullet will spawn
    public Transform firePoint;

    public GameObject cannon;
    Vector3 cannonInitialPosition;

    // Speed at which the bullet will travel
    public float bulletSpeed = 10f;

    public float coolDownTime = 1f;
    private float lastFireTime = 0f;

    public Slider rotationSlider;

    public Button fireButton;

    SpriteRenderer spriteRenderer;

    public GameObject readyToFireIndicator;
    SpriteRenderer readyToFireIndicatorSpriteRenderer;

    bool canFire = true;

    public extOSC.OSCReceiver oscReceiver;
    public extOSC.OSCTransmitter oscTransmitter;


    private int etatEnMemoire = 1;


    public bool getCanFire()
    {
        return canFire;
    }

    public void SetPlayerRotation(float angle)
    {
        Quaternion newRotation = Quaternion.Euler(0f, 0f, angle);
        transform.rotation = newRotation;
    }

    void rotationSlider_OnValueChanged(float value)
    {
        SetPlayerRotation(value * -1f);
    }

    void Start()
    {
        rotationSlider.onValueChanged.AddListener(rotationSlider_OnValueChanged);

        spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.color = Color.white;

        cannonInitialPosition = cannon.transform.localPosition;

        readyToFireIndicatorSpriteRenderer = readyToFireIndicator.GetComponent<SpriteRenderer>();

        oscReceiver.Bind("/angle", TraiterOscAngle);
        oscReceiver.Bind("/key", TraiterOscKey);

    }

    void FixedUpdate()
    {
        // |-- Recoil animation
        float recoilAmount = (Time.time - lastFireTime) / coolDownTime;
        recoilAmount = Mathf.Clamp01(recoilAmount);
        cannon.transform.localPosition =
            new Vector3(0f, -0.3f * (1f - recoilAmount), 0f) + cannonInitialPosition;
        // |--
       
        // |--  Update canFire based on cooldown
        if (Time.time - lastFireTime >= coolDownTime)
        {
            canFire = true;
            readyToFireIndicatorSpriteRenderer.color = Color.green;
            var oSCMessage = new OSCMessage("/pixel");
            oSCMessage.AddValue(OSCValue.Int(0)); 
            oSCMessage.AddValue(OSCValue.Int(255)); 
            oSCMessage.AddValue(OSCValue.Int(0));
            oscTransmitter.Send(oSCMessage);
        }
        else
        {
            canFire = false;
            readyToFireIndicatorSpriteRenderer.color = Color.black;
            var oSCMessage = new OSCMessage("/key");
            oSCMessage.AddValue(OSCValue.Int(0));
            oSCMessage.AddValue(OSCValue.Int(0));
            oSCMessage.AddValue(OSCValue.Int(0));
            oscTransmitter.Send(oSCMessage);

        }
        // |--
    }

    public void Shoot()
    {

        if (canFire)
        {
            lastFireTime = Time.time;

            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

            Vector2 direction = firePoint.up;

            rb.velocity = direction * bulletSpeed;
        }
    }

    public static float Proportion(float value, float inputMin, float inputMax, float outputMin, float outputMax)
    {
        return Mathf.Clamp(((value - inputMin) / (inputMax - inputMin) * (outputMax - outputMin) + outputMin), outputMin, outputMax);
    }



    void TraiterOscAngle(OSCMessage message)
    {

        int value = message.Values[0].IntValue;
        float angle = Proportion(value, 0, 4095, -120, 120);

        Quaternion newRotation = Quaternion.Euler(0f, 0f, angle);
        transform.rotation = newRotation;
    }

    void TraiterOscKey(OSCMessage message)
    {

        int nouveauEtat = message.Values[0].IntValue; 

        if (etatEnMemoire != nouveauEtat)
        { 
            etatEnMemoire = nouveauEtat; 

            if (nouveauEtat == 0)
            {

                if (canFire)
                {
                    lastFireTime = Time.time;

                    GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

                    Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

                    Vector2 direction = firePoint.up;

                    rb.velocity = direction * bulletSpeed;
                }
            }

        }
    }

}
