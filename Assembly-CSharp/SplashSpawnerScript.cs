using UnityEngine;

public class SplashSpawnerScript : MonoBehaviour
{
	public GameObject BloodSplash;

	public YandereScript Yandere;

	public bool Bloody;

	public bool FootUp;

	public float DownThreshold;

	public float UpThreshold;

	public float Height;

	private void Update()
	{
		if (!FootUp)
		{
			if (base.transform.position.y > Yandere.transform.position.y + UpThreshold)
			{
				FootUp = true;
			}
		}
		else
		{
			if (!(base.transform.position.y < Yandere.transform.position.y + DownThreshold))
			{
				return;
			}
			FootUp = false;
			if (Bloody)
			{
				GameObject gameObject = Object.Instantiate(BloodSplash, new Vector3(base.transform.position.x, Yandere.transform.position.y, base.transform.position.z), Quaternion.identity);
				gameObject.transform.eulerAngles = new Vector3(-90f, gameObject.transform.eulerAngles.y, gameObject.transform.eulerAngles.z);
				if (Yandere.StudentManager.CensorBlood)
				{
					gameObject.GetComponent<ParticleSystem>().startColor = new Color(1f, 0.5f, 1f, 1f);
				}
				Bloody = false;
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.name == "BloodPool(Clone)")
		{
			Bloody = true;
		}
	}
}
