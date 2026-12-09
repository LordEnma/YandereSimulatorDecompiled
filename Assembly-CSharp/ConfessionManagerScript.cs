using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ConfessionManagerScript : MonoBehaviour
{
	public ShoulderCameraScript ShoulderCamera;

	public StudentManagerScript StudentManager;

	public HeartbrokenScript Heartbroken;

	public JukeboxScript OriginalJukebox;

	public CosmeticScript OsanaCosmetic;

	public ConfessionDataScript[] ConfessionData;

	public AudioClip ConfessionAccepted;

	public AudioClip ConfessionRejected;

	public AudioClip ConfessionGiggle;

	public AudioClip[] ConfessionMusic;

	public GameObject OriginalBlossoms;

	public GameObject HeartBeatCamera;

	public GameObject MainCamera;

	public Transform ConfessionCamera;

	public Transform OriginalPOV;

	public Transform ReactionPOV;

	public Transform SenpaiNeck;

	public Transform SenpaiPOV;

	public Transform NewTree;

	public string[] ConfessSubs;

	public string[] AcceptSubs;

	public string[] RejectSubs;

	public float[] ConfessTimes;

	public float[] AcceptTimes;

	public float[] RejectTimes;

	public UISprite TimelessDarkness;

	public UISprite ContinueButton;

	public UILabel ContinueLabel;

	public UILabel SubtitleLabel;

	public UISprite Darkness;

	public UIPanel Panel;

	public AudioSource MyAudio;

	public AudioSource Jukebox;

	public Animation Yandere;

	public Animation Senpai;

	public Animation Osana;

	public Renderer[] NewTears;

	public Renderer Tears;

	public float RightTearSpeed;

	public float RightTearTimer;

	public float LeftTearSpeed;

	public float LeftTearTimer;

	public float RotateSpeed;

	public float TearSpeed;

	public float TearTimer;

	public float Timer;

	public bool ReverseRightTears;

	public bool ReverseLeftTears;

	public bool CheatRejection;

	public bool ReverseTears;

	public bool Eighties;

	public bool Skipping;

	public bool FadeOut;

	public bool Custom;

	public bool Reject;

	public int TearPhase;

	public int Offset;

	public int Phase;

	public int Week;

	public int MusicID;

	public int SubID;

	public string MalePrefix;

	public AudioClip EmptyClip;

	public string[] RivalNames;

	private void Start()
	{
		Eighties = StudentManager.Eighties;
		Custom = GameGlobals.CustomMode;
		Week = DateGlobals.Week;
		if (Eighties || Custom)
		{
			Week = 1;
		}
		if (Week == 1)
		{
			Offset = 3;
		}
		Debug.Log("ConfessionManager is now firing Start()");
		ConfessionCamera.gameObject.SetActive(value: false);
		if (GameGlobals.FemaleSenpai)
		{
			Senpai.transform.localScale = new Vector3(0.95f, 0.95f, 0.95f);
		}
		StudentManager.Yandere.Class.Portal.EndEvents();
		StudentManager.Students[StudentManager.RivalID].BookBag.SetActive(value: false);
		Senpai["SenpaiConfession"].speed = 0.9f;
		TimelessDarkness.color = new Color(0f, 0f, 0f, 0f);
		Darkness.color = new Color(0f, 0f, 0f, 0f);
		SubtitleLabel.text = "";
		ContinueButton.alpha = 0f;
		if (Eighties && !Custom)
		{
			ConfessionMusic[1] = ConfessionMusic[5];
			ConfessionMusic[2] = ConfessionMusic[5];
			ConfessionMusic[3] = ConfessionMusic[5];
			ConfessionMusic[4] = ConfessionMusic[5];
			Jukebox.clip = ConfessionMusic[5];
			ContinueLabel.text = "CONTINUE";
			StudentManager.EightiesifyLabel(ContinueLabel);
			ContinueButton.transform.localPosition = new Vector3(680f, 370f, 0f);
			ContinueButton.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			ContinueLabel.transform.localPosition = new Vector3(-30f, 2.5f, 0f);
		}
		else if (Custom)
		{
			Debug.Log("ConfessionManager is now firing PopulateArrays()");
			PopulateArrays(DateGlobals.Week);
			MyAudio.clip = EmptyClip;
			ConfessionAccepted = EmptyClip;
			ConfessionRejected = EmptyClip;
		}
		else if (DateGlobals.Week > 1)
		{
			ConfessSubs = ConfessionData[Week].ConfessSubs;
			AcceptSubs = ConfessionData[Week].AcceptSubs;
			RejectSubs = ConfessionData[Week].RejectSubs;
			ConfessTimes = ConfessionData[Week].ConfessTimes;
			AcceptTimes = ConfessionData[Week].AcceptTimes;
			RejectTimes = ConfessionData[Week].RejectTimes;
			MyAudio.clip = ConfessionData[Week].ConfessionSpeech;
			ConfessionAccepted = ConfessionData[Week].ConfessionAccepted;
			ConfessionRejected = ConfessionData[Week].ConfessionRejected;
		}
		Time.timeScale = 1f;
	}

	private void Update()
	{
		Timer += Time.deltaTime;
		if (Phase == -1)
		{
			TimelessDarkness.color = new Color(TimelessDarkness.color.r, TimelessDarkness.color.g, TimelessDarkness.color.b, Mathf.MoveTowards(TimelessDarkness.color.a, 1f, Time.deltaTime));
			Panel.alpha = Mathf.MoveTowards(Panel.alpha, 0f, Time.deltaTime);
			OriginalJukebox.Volume = Mathf.MoveTowards(OriginalJukebox.Volume, 0f, Time.deltaTime);
			if (TimelessDarkness.color.a == 1f && Timer > 2f)
			{
				TimelessDarkness.color = new Color(0f, 0f, 0f, 0f);
				Darkness.color = new Color(0f, 0f, 0f, 1f);
				Debug.Log("This is the exact moment that the main camera should be disabled and the confession camera should be enabled.");
				ConfessionCamera.gameObject.SetActive(value: true);
				MainCamera.SetActive(value: false);
				OsanaCosmetic = StudentManager.Students[StudentManager.RivalID].Cosmetic;
				Osana = StudentManager.Students[StudentManager.RivalID].CharacterAnimation;
				Tears = StudentManager.Students[StudentManager.RivalID].Tears;
				Senpai = StudentManager.Students[1].CharacterAnimation;
				SenpaiNeck = StudentManager.Students[1].Neck;
				if (!StudentManager.Students[StudentManager.RivalID].Male)
				{
					Osana[OsanaCosmetic.Student.ShyAnim].weight = 0f;
				}
				else
				{
					Senpai.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
					MalePrefix = "Male";
				}
				Senpai["SenpaiConfession"].speed = 0.9f;
				OriginalBlossoms.SetActive(value: false);
				Tears.gameObject.SetActive(value: true);
				Tears.materials[0].SetFloat("_TearReveal", 0f);
				Tears.materials[1].SetFloat("_TearReveal", 0f);
				Osana.transform.position = new Vector3(0f, 6.6f, 119.5f);
				Senpai.transform.position = new Vector3(0f, 6.6f, 119.5f);
				Osana.transform.eulerAngles = new Vector3(0f, 180f, 0f);
				Senpai.transform.eulerAngles = new Vector3(0f, 180f, 0f);
				Debug.Log("Now activating blush.");
				OsanaCosmetic.MyRenderer.materials[OsanaCosmetic.FaceID].SetFloat("_BlendAmount", 1f);
				OsanaCosmetic.MyRenderer.materials[OsanaCosmetic.SkinID].SetFloat("_BlendAmount", 0f);
				OsanaCosmetic.MyRenderer.materials[OsanaCosmetic.UniformID].SetFloat("_BlendAmount", 1f);
				if (OsanaCosmetic.Student.Schoolwear == 3)
				{
					Debug.Log("Now attempting to activate blush on the correct material.");
					OsanaCosmetic.MyRenderer.materials[0].SetFloat("_BlendAmount", 0f);
					OsanaCosmetic.MyRenderer.materials[1].SetFloat("_BlendAmount", 0f);
					OsanaCosmetic.MyRenderer.materials[2].SetFloat("_BlendAmount", 1f);
					OsanaCosmetic.MyRenderer.materials[0].SetFloat("_BlendAmount1", 0f);
					OsanaCosmetic.MyRenderer.materials[1].SetFloat("_BlendAmount1", 0f);
					OsanaCosmetic.MyRenderer.materials[2].SetFloat("_BlendAmount1", 0f);
				}
				Debug.Log("The characters were told to perform their confession animations.");
				Senpai.Play("SenpaiConfession");
				Osana.Play(MalePrefix + "OsanaConfession");
				OriginalBlossoms.SetActive(value: false);
				HeartBeatCamera.SetActive(value: false);
				if (!Eighties)
				{
					Debug.Log("MyAudio is being commanded to Play() on this frame.");
					MyAudio.Play();
				}
				Jukebox.Play();
				Timer = 0f;
				Phase++;
				Yandere.transform.parent.position = new Vector3(5f, 5.73f, 119f);
				Yandere.transform.parent.eulerAngles = new Vector3(0f, -90f, 0f);
				NewTree.localPosition = new Vector3(0f, -0.1082915f, -0.5f);
				NewTree.localScale = new Vector3(50f, 50f, 100f);
			}
		}
		else if (Phase == 0)
		{
			if (Darkness.color.a < 0.0001f)
			{
				ContinueButton.alpha = Mathf.MoveTowards(ContinueButton.alpha, 1f, Time.deltaTime);
				if (ContinueButton.alpha == 1f && Input.GetButtonDown(InputNames.Xbox_A))
				{
					Timer = 11f;
				}
			}
			if (Timer > 11f)
			{
				if (!CheatRejection)
				{
					ContinueButton.alpha = 0f;
					FadeOut = true;
					Timer = 0f;
					Phase++;
				}
				else if (Osana[MalePrefix + RivalNames[Week] + "ConfessionRejected"].time < 45f)
				{
					Senpai.CrossFade("SenpaiConfessionRejected", 1f);
					Osana[MalePrefix + RivalNames[Week] + "ConfessionRejected"].time = 45f;
					Osana.CrossFade(MalePrefix + RivalNames[Week] + "ConfessionRejected", 1f);
				}
			}
			else
			{
				StudentManager.Students[StudentManager.RivalID].MyRenderer.enabled = true;
				StudentManager.Students[1].MyRenderer.enabled = true;
			}
		}
		else if (Phase == 1)
		{
			if (Timer > 2f)
			{
				ConfessionCamera.eulerAngles = SenpaiPOV.eulerAngles;
				ConfessionCamera.position = SenpaiPOV.position;
				Senpai.gameObject.SetActive(value: false);
				Osana[MalePrefix + RivalNames[Week] + "Confession"].time = 11f;
				MyAudio.time = 8f;
				if (!Eighties && !Custom && Week > 1)
				{
					StudentManager.Students[StudentManager.RivalID].Cosmetic.ResetBlendshapes();
					Debug.Log("Animation begins now. Audio begins playing now.");
					Osana[MalePrefix + RivalNames[Week] + "Confession"].time = 0f;
					Osana.Play(MalePrefix + RivalNames[Week] + "Confession");
					Tears.gameObject.SetActive(value: false);
					NewTears = StudentManager.Students[StudentManager.RivalID].NewTears;
					NewTears[1].gameObject.SetActive(value: true);
					NewTears[2].gameObject.SetActive(value: true);
					NewTears[1].materials[0].SetFloat("_TearReveal", 0f);
					NewTears[1].materials[1].SetFloat("_TearReveal", 0f);
					NewTears[2].materials[0].SetFloat("_TearReveal", 0f);
					NewTears[2].materials[1].SetFloat("_TearReveal", 0f);
					Jukebox.loop = true;
					MyAudio.time = 0f;
					MyAudio.Play();
				}
				MyAudio.volume = 1f;
				FadeOut = false;
				Timer = 0f;
				Phase++;
			}
		}
		else if (Phase == 2)
		{
			if (SubID < ConfessTimes.Length && Osana[MalePrefix + RivalNames[Week] + "Confession"].time > ConfessTimes[SubID] + (float)Offset)
			{
				if (!Eighties || Custom)
				{
					SubtitleLabel.text = ConfessSubs[SubID] ?? "";
				}
				else
				{
					SubtitleLabel.text = "(Your rival confesses her feelings to Senpai...)";
					if (SubID > 0)
					{
						ContinueButton.alpha = 1f;
					}
				}
				SubID++;
			}
			RotateSpeed += Time.deltaTime * 0.2f;
			ConfessionCamera.eulerAngles = Vector3.Lerp(ConfessionCamera.eulerAngles, new Vector3(0f, 0f, 0f), Time.deltaTime * RotateSpeed);
			ConfessionCamera.position = Vector3.Lerp(ConfessionCamera.position, new Vector3(0f, 7.85f, 118f), Time.deltaTime * RotateSpeed);
			if (Darkness.color.a < 0.0001f)
			{
				ContinueButton.alpha = Mathf.MoveTowards(ContinueButton.alpha, 1f, Time.deltaTime);
				if (ContinueButton.alpha == 1f && Input.GetButtonDown(InputNames.Xbox_A))
				{
					ConfessionCamera.eulerAngles = new Vector3(0f, 0f, 0f);
					ConfessionCamera.position = new Vector3(0f, 7.85f, 118f);
					Osana[MalePrefix + RivalNames[Week] + "Confession"].time = Osana[MalePrefix + RivalNames[Week] + "Confession"].length;
					ContinueButton.alpha = 0f;
				}
			}
			if (!Eighties && !Custom && Week > 1 && Week == 2)
			{
				if (MyAudio.time > 125f)
				{
					Jukebox.volume = Mathf.MoveTowards(Jukebox.volume, 0f, Time.deltaTime * 0.05f);
				}
				if (MyAudio.time > 133f && !StudentManager.Students[StudentManager.RivalID].AnimatedEyes[1].gameObject.activeInHierarchy)
				{
					OsanaCosmetic.Student.AnimatedEyes[1].gameObject.SetActive(value: true);
					OsanaCosmetic.Student.AnimatedEyes[2].gameObject.SetActive(value: true);
					OsanaCosmetic.RightEyeRenderer.gameObject.SetActive(value: false);
					OsanaCosmetic.LeftEyeRenderer.gameObject.SetActive(value: false);
					OsanaCosmetic.RightIrisLight.gameObject.SetActive(value: false);
					OsanaCosmetic.LeftIrisLight.gameObject.SetActive(value: false);
				}
			}
			if (Osana[MalePrefix + RivalNames[Week] + "Confession"].time >= Osana[MalePrefix + RivalNames[Week] + "Confession"].length)
			{
				ContinueButton.alpha = 0f;
				if (StudentManager.SabotageProgress > 4 || StudentManager.StudentReps[StudentManager.RivalID] < -100f)
				{
					Reject = true;
				}
				if (!Reject)
				{
					Osana.CrossFade(MalePrefix + RivalNames[Week] + "ConfessionAccepted");
					MyAudio.clip = ConfessionAccepted;
				}
				else
				{
					Osana.CrossFade(MalePrefix + RivalNames[Week] + "ConfessionRejected");
					MyAudio.clip = ConfessionRejected;
				}
				if (!Eighties && !Custom && Week > 1 && Week == 2)
				{
					OsanaCosmetic.Student.AnimatedEyes[1].gameObject.SetActive(value: true);
					OsanaCosmetic.Student.AnimatedEyes[2].gameObject.SetActive(value: true);
					OsanaCosmetic.RightEyeRenderer.gameObject.SetActive(value: false);
					OsanaCosmetic.LeftEyeRenderer.gameObject.SetActive(value: false);
					OsanaCosmetic.RightIrisLight.gameObject.SetActive(value: false);
					OsanaCosmetic.LeftIrisLight.gameObject.SetActive(value: false);
				}
				MyAudio.time = 0f;
				MyAudio.Play();
				Jukebox.Stop();
				if (Eighties)
				{
					MyAudio.volume = 0f;
				}
				SubtitleLabel.text = "";
				RotateSpeed = 0f;
				SubID = 0;
				Timer = 0f;
				Phase++;
			}
		}
		else if (Phase == 3)
		{
			if (!Reject)
			{
				float num = 0f;
				float num2 = 0f;
				if (Eighties || Custom || Week == 1)
				{
					num = 10f;
					num2 = 43f;
				}
				else if (Week == 2)
				{
					num = 7f;
					num2 = 48f;
				}
				if (SubID < AcceptTimes.Length && Osana[MalePrefix + RivalNames[Week] + "ConfessionAccepted"].time > AcceptTimes[SubID])
				{
					if (!Eighties || Custom)
					{
						SubtitleLabel.text = AcceptSubs[SubID] ?? "";
					}
					else
					{
						SubtitleLabel.text = "Senpai accepts your rival's confession...";
					}
					SubID++;
				}
				if (Eighties || Custom || Week == 1)
				{
					if (TearPhase == 0)
					{
						if (Timer > 26f)
						{
							ReverseTears = true;
							TearSpeed = 5f;
							TearPhase++;
						}
					}
					else if (TearPhase == 1)
					{
						if ((double)Timer > 33.33333)
						{
							ReverseTears = true;
							TearSpeed = 5f;
							TearPhase++;
						}
					}
					else if (TearPhase == 2)
					{
						if (Timer > 39f)
						{
							ReverseTears = true;
							TearSpeed = 5f;
							TearPhase++;
						}
					}
					else if (TearPhase == 3 && Timer > 40f)
					{
						TearPhase++;
					}
				}
				else if (Week == 2)
				{
					if (TearPhase == 0)
					{
						if (Timer > 19.5f)
						{
							ReverseLeftTears = true;
							LeftTearSpeed = 5f;
							TearPhase++;
						}
					}
					else if (TearPhase == 1)
					{
						if (Timer > 31.15f)
						{
							ReverseRightTears = true;
							ReverseLeftTears = true;
							RightTearSpeed = 5f;
							LeftTearSpeed = 5f;
							TearPhase++;
						}
					}
					else if (TearPhase == 2)
					{
						if (Timer > 40f)
						{
							TearPhase++;
						}
					}
					else if (TearPhase == 3 && Timer > 45f)
					{
						TearPhase++;
					}
				}
				if (Timer > num)
				{
					if (!Jukebox.isPlaying)
					{
						Jukebox.clip = ConfessionMusic[4];
						Jukebox.loop = true;
						Jukebox.volume = 0f;
						Jukebox.Play();
					}
					Jukebox.volume = Mathf.MoveTowards(Jukebox.volume, 0.05f, Time.deltaTime * 0.01f);
					if (!ReverseTears)
					{
						TearTimer = Mathf.MoveTowards(TearTimer, 1f, Time.deltaTime * TearSpeed);
					}
					else
					{
						TearTimer = Mathf.MoveTowards(TearTimer, 0f, Time.deltaTime * TearSpeed);
						if (TearTimer == 0f)
						{
							ReverseTears = false;
							TearSpeed = 0.2f;
						}
					}
					if (TearPhase < 4)
					{
						Tears.materials[0].SetFloat("_TearReveal", TearTimer);
					}
					Tears.materials[1].SetFloat("_TearReveal", TearTimer);
					if (NewTears.Length != 0 && NewTears[1] != null)
					{
						if (!ReverseLeftTears)
						{
							LeftTearTimer = Mathf.MoveTowards(LeftTearTimer, 1f, Time.deltaTime * LeftTearSpeed);
						}
						else
						{
							LeftTearTimer = Mathf.MoveTowards(LeftTearTimer, 0f, Time.deltaTime * LeftTearSpeed);
							if (LeftTearTimer == 0f)
							{
								ReverseLeftTears = false;
								LeftTearSpeed = 0.2f;
							}
						}
						if (!ReverseRightTears)
						{
							RightTearTimer = Mathf.MoveTowards(RightTearTimer, 1f, Time.deltaTime * RightTearSpeed);
						}
						else
						{
							RightTearTimer = Mathf.MoveTowards(RightTearTimer, 0f, Time.deltaTime * RightTearSpeed);
							if (RightTearTimer == 0f)
							{
								ReverseRightTears = false;
								RightTearSpeed = 0.2f;
							}
						}
						if (TearPhase < 4)
						{
							NewTears[1].materials[0].SetFloat("_TearReveal", LeftTearTimer);
							NewTears[2].materials[0].SetFloat("_TearReveal", RightTearTimer);
						}
						NewTears[1].materials[1].SetFloat("_TearReveal", LeftTearTimer);
						NewTears[2].materials[1].SetFloat("_TearReveal", RightTearTimer);
					}
				}
				if (Darkness.color.a < 0.0001f)
				{
					if (SubID > 0)
					{
						ContinueButton.alpha = Mathf.MoveTowards(ContinueButton.alpha, 1f, Time.deltaTime);
					}
					if (ContinueButton.alpha == 1f && Input.GetButtonDown(InputNames.Xbox_A))
					{
						Debug.Log("Skippin'.");
						MyAudio.enabled = false;
						MyAudio.volume = 0f;
						MyAudio.Stop();
						Skipping = true;
						Timer = num2;
					}
				}
				if (Timer >= num2)
				{
					if (!Tears.gameObject.activeInHierarchy)
					{
						Tears.gameObject.SetActive(value: true);
						if (NewTears.Length != 0 && NewTears[1] != null)
						{
							NewTears[1].gameObject.SetActive(value: false);
							NewTears[2].gameObject.SetActive(value: false);
						}
					}
					ContinueButton.alpha = 0f;
					TearSpeed = 0.1f;
					FadeOut = true;
					Timer = 0f;
					Phase++;
				}
			}
			else
			{
				float num3 = 0f;
				float num4 = 0f;
				float num5 = 0f;
				if (Eighties || Custom || Week == 1)
				{
					num3 = 47f;
					num4 = 41f;
					num5 = 51f;
				}
				else if (Week == 2)
				{
					num3 = 53.436f;
					num4 = 50f;
					num5 = 60f;
				}
				if (SubID < RejectTimes.Length && Osana[MalePrefix + RivalNames[Week] + "ConfessionRejected"].time > RejectTimes[SubID])
				{
					if (!Eighties || Custom)
					{
						SubtitleLabel.text = RejectSubs[SubID] ?? "";
					}
					else
					{
						SubtitleLabel.text = "(Senpai rejects your rival's confession!)";
					}
					SubID++;
				}
				if (Eighties && !Custom && Timer < 41f)
				{
					Osana[MalePrefix + RivalNames[Week] + "ConfessionRejected"].time = 41f;
					Timer = 41f;
				}
				if (Timer > num4)
				{
					Tears.gameObject.SetActive(value: true);
					TearTimer = Mathf.MoveTowards(TearTimer, 1f, Time.deltaTime * TearSpeed);
					Tears.materials[0].SetFloat("_TearReveal", TearTimer);
					Tears.materials[1].SetFloat("_TearReveal", TearTimer);
				}
				if (Timer > num3)
				{
					RotateSpeed += Time.deltaTime * 0.01f;
					ConfessionCamera.eulerAngles = new Vector3(ConfessionCamera.eulerAngles.x, ConfessionCamera.eulerAngles.y - RotateSpeed * 2f, ConfessionCamera.eulerAngles.z);
					ConfessionCamera.position = new Vector3(ConfessionCamera.position.x, ConfessionCamera.position.y, ConfessionCamera.position.z - RotateSpeed * 0.05f);
				}
				if (Darkness.color.a < 0.0001f)
				{
					if (SubID > 0)
					{
						ContinueButton.alpha = Mathf.MoveTowards(ContinueButton.alpha, 1f, Time.deltaTime);
					}
					if (ContinueButton.alpha == 1f && Input.GetButtonDown(InputNames.Xbox_A))
					{
						Debug.Log("Skippin'.");
						MyAudio.enabled = false;
						MyAudio.volume = 0f;
						MyAudio.Stop();
						Skipping = true;
						Timer = num5;
					}
				}
				if (Timer > num5)
				{
					ContinueButton.alpha = 0f;
					FadeOut = true;
					Timer = 0f;
					Phase++;
				}
			}
		}
		else if (Phase == 4)
		{
			if (Reject)
			{
				RotateSpeed += Time.deltaTime * 0.01f;
				ConfessionCamera.eulerAngles = new Vector3(ConfessionCamera.eulerAngles.x, ConfessionCamera.eulerAngles.y - RotateSpeed * 2f, ConfessionCamera.eulerAngles.z);
				ConfessionCamera.position = new Vector3(ConfessionCamera.position.x, ConfessionCamera.position.y, ConfessionCamera.position.z - RotateSpeed * 0.05f);
			}
			if (Timer > 2f)
			{
				ConfessionCamera.eulerAngles = OriginalPOV.eulerAngles;
				ConfessionCamera.position = OriginalPOV.position;
				Senpai.gameObject.SetActive(value: true);
				if (!GameGlobals.CustomMode)
				{
					Senpai.transform.localScale = new Vector3(0.94f, 0.94f, 0.94f);
				}
				if (!Reject)
				{
					Osana.Play(MalePrefix + "OsanaConfessionAccepted");
					Osana[MalePrefix + "OsanaConfessionAccepted"].time = 47f;
					Senpai.Play("SenpaiConfessionAccepted");
					Senpai["SenpaiConfessionAccepted"].time = 47f;
					Yandere.Play("YandereConfessionAccepted");
					StudentManager.Yandere.LoseGentleEyes();
				}
				else
				{
					Osana.Play(MalePrefix + "OsanaConfessionRejected");
					Osana[MalePrefix + "OsanaConfessionRejected"].time = 47f;
					Senpai.Play("SenpaiConfessionRejected");
					Senpai["SenpaiConfessionRejected"].time += 2f;
				}
				if (Skipping)
				{
					if (!Reject)
					{
						Osana.Play(MalePrefix + "OsanaConfessionAccepted");
						Osana[MalePrefix + "OsanaConfessionAccepted"].time = 47f;
						Senpai.Play("SenpaiConfessionAccepted");
						Senpai["SenpaiConfessionAccepted"].time = 47f;
						StudentManager.Yandere.LoseGentleEyes();
					}
					else
					{
						Osana.Play(MalePrefix + "OsanaConfessionRejected");
						Osana[MalePrefix + "OsanaConfessionRejected"].time = 47f;
						Senpai.Play("SenpaiConfessionRejected");
						Senpai["SenpaiConfessionRejected"].time = 47f;
					}
				}
				SubtitleLabel.text = "";
				FadeOut = false;
				RotateSpeed = 0f;
				Timer = 0f;
				Phase++;
			}
		}
		else if (Phase == 5)
		{
			if (Timer > 5f)
			{
				if (Reject)
				{
					Yandere.Play("YandereConfessionRejected");
					StudentManager.Yandere.LoseGentleEyes();
				}
				Jukebox.pitch = Mathf.MoveTowards(Jukebox.pitch, 0f, Time.deltaTime * 0.1f);
				RotateSpeed += Time.deltaTime * 0.5f;
				ConfessionCamera.position = Vector3.Lerp(ConfessionCamera.position, new Vector3(7f, 7f, 118.5f), Time.deltaTime * RotateSpeed);
				if (Timer > 10f)
				{
					Debug.Log("ConfessionManager has reached this part of the code.");
					if (Reject)
					{
						AudioSource.PlayClipAtPoint(ConfessionGiggle, Yandere.transform.position);
					}
					ConfessionCamera.eulerAngles = ReactionPOV.eulerAngles;
					ConfessionCamera.position = ReactionPOV.position;
					RotateSpeed = 0f;
					Timer = 0f;
					Phase++;
				}
			}
		}
		else if (Phase == 6)
		{
			Jukebox.pitch = Mathf.MoveTowards(Jukebox.pitch, 0f, Time.deltaTime * 0.1f);
			if (!Reject)
			{
				if (!Heartbroken.Confessed)
				{
					Debug.Log("Now re-positioning the camera to see Yandere-chan's reaction to the confession.");
					StudentManager.ClubManager.enabled = false;
					MainCamera.transform.eulerAngles = ConfessionCamera.eulerAngles;
					MainCamera.transform.position = ConfessionCamera.position;
					Heartbroken.Confessed = true;
					MainCamera.SetActive(value: true);
					MainCamera.GetComponent<Camera>().enabled = true;
					StudentManager.Yandere.RPGCamera.enabled = false;
					ShoulderCamera.OverShoulder = false;
					ShoulderCamera.enabled = true;
					ShoulderCamera.Noticed = true;
					ShoulderCamera.Skip = true;
				}
				ConfessionCamera.position = MainCamera.transform.position;
			}
			else
			{
				RotateSpeed += Time.deltaTime * 0.5f;
				ConfessionCamera.position = Vector3.Lerp(ConfessionCamera.position, new Vector3(4f, 7f, 119f), Time.deltaTime * RotateSpeed);
				if (Timer > 5f)
				{
					FadeOut = true;
					if (Darkness.color.a == 1f)
					{
						Debug.Log("Confession cutscene ended. Deciding where to go next.");
						StudentManager.RivalEliminated = true;
						StudentManager.Yandere.Police.EndOfDay.RivalEliminationMethod = RivalEliminationType.Rejected;
						MainCamera.SetActive(value: true);
						base.gameObject.SetActive(value: false);
						StudentManager.Clock.PresentTime = 1080f;
						StudentManager.Clock.StopTime = false;
						StudentManager.Yandere.HUD.alpha = 1f;
						StudentManager.Police.Darkness.color = new Color(0f, 0f, 0f, 1f);
						StudentManager.Police.gameObject.SetActive(value: true);
						StudentManager.Police.BeginConfession = false;
						StudentManager.Police.enabled = true;
						if (StudentManager.Police.EndOfDay.Phase == 25)
						{
							StudentManager.Police.EndOfDay.Phase = 13;
							StudentManager.Police.EndOfDay.Darken = true;
							StudentManager.Police.EndOfDay.EndOfDayDarkness.alpha = 1f;
							StudentManager.Police.EndOfDay.gameObject.SetActive(value: true);
						}
					}
				}
			}
		}
		if (FadeOut)
		{
			Darkness.color = new Color(0f, 0f, 0f, Mathf.MoveTowards(Darkness.color.a, 1f, Time.deltaTime * 0.5f));
		}
		else
		{
			Darkness.color = new Color(0f, 0f, 0f, Mathf.MoveTowards(Darkness.color.a, 0f, Time.deltaTime * 0.5f));
		}
	}

	private void LateUpdate()
	{
		if (Phase > 4 && Reject)
		{
			SenpaiNeck.eulerAngles = new Vector3(SenpaiNeck.eulerAngles.x + 15f, SenpaiNeck.eulerAngles.y, SenpaiNeck.eulerAngles.z);
		}
	}

	public void PopulateArrays(int week)
	{
		string text = Application.streamingAssetsPath + "/CustomMode/Confessions";
		string text2 = text + "/Confess" + week + ".txt";
		string text3 = text + "/Accept" + week + ".txt";
		string text4 = text + "/Reject" + week + ".txt";
		Debug.Log("Attempting to read file at " + text2);
		if (!File.Exists(text2) || !File.Exists(text3) || !File.Exists(text4))
		{
			Debug.Log("One or more required files are missing.");
		}
		else
		{
			Debug.Log("Confess1.txt, Accept1.txt, and Reject1.txt are all confirmed to exist.");
		}
		ConfessSubs = ReadAndCleanFile(text2);
		AcceptSubs = ReadAndCleanFile(text3);
		RejectSubs = ReadAndCleanFile(text4);
	}

	private string[] ReadAndCleanFile(string filePath)
	{
		Debug.Log("Now attempting to ''ReadAndCleanFile''.");
		try
		{
			string[] array = File.ReadAllLines(filePath);
			Debug.Log("lines is: " + array);
			List<string> list = new List<string>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					Debug.Log("''IsNullOrWhiteSpace'' was true.");
					continue;
				}
				string item = text.Replace("Senpai:", string.Empty).Replace("Rival:", string.Empty).Trim();
				list.Add(item);
			}
			return list.ToArray();
		}
		catch (Exception ex)
		{
			Console.WriteLine("Error reading file " + filePath + ": " + ex.Message);
			return new string[0];
		}
	}
}
