using UnityEngine;

public class spinner : MonoBehaviour
{
    public float speed;

    public Transform Target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position += new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")) * Time.deltaTime;

        if (Target == null) return;

        var direction = Target.position - transform.position;
        direction.Normalize();
        var TargetAngle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;

        var rot = Quaternion.Euler(0, 0, -TargetAngle);
        var currentAngle = this.transform.eulerAngles.z;
        var newAngle = Mathf.LerpAngle(currentAngle, TargetAngle, speed * Time.deltaTime);
        var newRot = Quaternion.Lerp(this.transform.rotation, rot, speed * Time.deltaTime);
        this.transform.rotation = newRot;

        Debug.Log($"Testing {TargetAngle} Dot is {Vector3.Dot(direction.normalized, this.transform.up)}");

        // mid boss is under attack bro
    }
}
