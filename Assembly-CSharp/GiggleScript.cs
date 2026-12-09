using UnityEngine;

public class GiggleScript : MonoBehaviour
{
	public GameObject EmptyGameObject;

	public GameObject Giggle;

	public StudentScript Student;

	public bool StudentIsBusy;

	public bool Distracted;

	public bool BangSnap;

	public int Frame;

	private void Start()
	{
		float num = 500f * (2f - SchoolGlobals.SchoolAtmosphere);
		base.transform.localScale = new Vector3(num, base.transform.localScale.y, num);
		if (base.transform.position.y < 0f)
		{
			base.transform.position = new Vector3(base.transform.position.x, 0f, base.transform.position.z);
		}
	}

	private void Update()
	{
		if (Frame > 1)
		{
			Object.Destroy(base.gameObject);
		}
		Frame++;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer != 9 || Distracted)
		{
			return;
		}
		Student = other.gameObject.GetComponent<StudentScript>();
		if (!(Student != null) || !Student.enabled)
		{
			return;
		}
		Debug.Log(Student.Name + " should be able to hear this distracting noise...");
		if (Student.Giggle == null)
		{
			if (Student.StudentManager.FacultyRoom.bounds.Contains(base.transform.position))
			{
				Debug.Log("This giggle is within the faculty room.");
			}
			if (!Student.Teacher && Student.Club != ClubType.Council && Student.StudentManager.FacultyRoom.bounds.Contains(base.transform.position))
			{
				Debug.Log("A student ignored a giggle coming from the faculty room.");
				if (Student.Yandere.NotificationManager.NotificationParent.childCount == 0)
				{
					Student.Yandere.NotificationManager.CustomText = "Students will not investigate that room.";
					Student.Yandere.NotificationManager.DisplayNotification(NotificationType.Custom);
					Student.Yandere.NotificationManager.CustomText = Student.Name + " will ignore that sound.";
					Student.Yandere.NotificationManager.DisplayNotification(NotificationType.Custom);
				}
				return;
			}
			if (Student.StudentManager.LockerRoomArea.bounds.Contains(base.transform.position) || Student.StudentManager.WestBathroomArea.bounds.Contains(base.transform.position) || Student.StudentManager.EastBathroomArea.bounds.Contains(base.transform.position) || (Student.Club != ClubType.Delinquent && Student.StudentManager.IncineratorArea.bounds.Contains(base.transform.position)) || Student.StudentManager.HeadmasterArea.bounds.Contains(base.transform.position))
			{
				Debug.Log("Ignored because the giggle came from a bathroom/locker room.");
				if (Student.Yandere.NotificationManager.NotificationParent.childCount == 0)
				{
					Student.Yandere.NotificationManager.CustomText = "Nobody will investigate a sound from there...";
					Student.Yandere.NotificationManager.DisplayNotification(NotificationType.Custom);
				}
				return;
			}
			if (Student.StudentManager.EastFountain.bounds.Contains(base.transform.position) || Student.StudentManager.WestFountain.bounds.Contains(base.transform.position))
			{
				Debug.Log("Ignored because the giggle was nearby a fountain.");
				if (Student.Yandere.NotificationManager.NotificationParent.childCount == 0)
				{
					Student.Yandere.NotificationManager.CustomText = "the sound of your giggle.";
					Student.Yandere.NotificationManager.DisplayNotification(NotificationType.Custom);
					Student.Yandere.NotificationManager.CustomText = "The fountain drowned out";
					Student.Yandere.NotificationManager.DisplayNotification(NotificationType.Custom);
				}
				return;
			}
			if (Student.SearchingForPhone)
			{
				Student.Yandere.NotificationManager.CustomText = Student.Name + " will ignore that sound.";
				Student.Yandere.NotificationManager.DisplayNotification(NotificationType.Custom);
				return;
			}
			if (Student.Clock.Period == 3 && Student.BusyAtLunch)
			{
				Debug.Log("BusyAtLunch was true.");
				StudentIsBusy = true;
			}
			if ((Student.StudentID == 47 || Student.StudentID == 49) && Student.StudentManager.ConvoManager.BothCharactersInPosition)
			{
				StudentIsBusy = true;
			}
			if (Student.MyPlate != null && Student.MyPlate.parent == Student.RightHand)
			{
				StudentIsBusy = true;
			}
			if (Student.StudentID == Student.StudentManager.RivalID || Student.StudentID == 1)
			{
				_ = Student.CurrentAction;
				_ = 10;
			}
			if (!Student.YandereVisible && !Student.Alarmed && !Student.Distracted && !Student.Wet && !Student.Slave && !Student.WitnessedMurder && !Student.WitnessedCorpse && !Student.Investigating && !Student.InEvent && !Student.Following && !Student.Confessing && !Student.Meeting && !Student.TurnOffRadio && !Student.Fleeing && !Student.Distracting && !Student.GoAway && !Student.FocusOnYandere && !StudentIsBusy && !Student.MyBento.Tampered && !Student.Headache && Student.Routine && !Student.VisitSenpaiDesk && !Student.Restless && Student.Actions[Student.Phase] != StudentActionType.Teaching && Student.Actions[Student.Phase] != StudentActionType.SitAndTakeNotes && Student.Actions[Student.Phase] != StudentActionType.Graffiti && Student.Actions[Student.Phase] != StudentActionType.Bully && Student.Actions[Student.Phase] != StudentActionType.Picnic && Student.AmnesiaTimer == 0f)
			{
				Student.CharacterAnimation.CrossFade(Student.IdleAnim);
				Giggle = Object.Instantiate(EmptyGameObject, new Vector3(base.transform.position.x, Student.transform.position.y, base.transform.position.z), Quaternion.identity);
				Student.Giggle = Giggle;
				Student.AnnoyedByGiggles++;
				if (Student.Pathfinding != null && !Student.Nemesis)
				{
					if (Student.Drownable)
					{
						Student.Drownable = false;
						Student.StudentManager.UpdateMe(Student.StudentID);
					}
					if (Student.ChalkDust.isPlaying)
					{
						Student.ChalkDust.Stop();
						Student.Pushable = false;
						Student.StudentManager.UpdateMe(Student.StudentID);
					}
					Student.Pathfinding.canSearch = false;
					Student.Pathfinding.canMove = false;
					Student.InvestigationPhase = 0;
					Student.InvestigationTimer = 0f;
					Student.Investigating = true;
					Student.EatingSnack = false;
					Student.SpeechLines.Stop();
					Student.ChalkDust.Stop();
					Student.DiscCheck = true;
					Student.Routine = false;
					Student.CleanTimer = 0f;
					Student.ReadPhase = 0;
					Student.StopPairing();
					if (Student.SunbathePhase > 2)
					{
						Student.SunbathePhase = 2;
					}
					if (Student.Persona != PersonaType.PhoneAddict && !Student.Sleuthing)
					{
						Student.SmartPhone.SetActive(value: false);
					}
					else if (!Student.Phoneless)
					{
						Student.SmartPhone.SetActive(value: true);
					}
					Student.OccultBook.SetActive(value: false);
					Student.Pen.SetActive(value: false);
					if (!Student.Male)
					{
						Student.Cigarette.SetActive(value: false);
						Student.Lighter.SetActive(value: false);
					}
					bool flag = false;
					if (Student.Bento.activeInHierarchy && Student.StudentID > 1 && Student.Bento.transform.parent != null)
					{
						flag = true;
					}
					Student.EmptyHands();
					bool flag2 = false;
					if (Student.CurrentAction == StudentActionType.Sunbathe && Student.SunbathePhase > 2)
					{
						Student.SunbathePhase = 2;
						flag2 = true;
					}
					if (((Student.Persona == PersonaType.PhoneAddict && !Student.Phoneless && !flag2) || Student.Persona == PersonaType.Sleuth || Student.StudentID == 20) && !Student.Phoneless)
					{
						Student.SmartPhone.SetActive(value: true);
					}
					if (flag)
					{
						GenericBentoScript component = Student.Bento.GetComponent<GenericBentoScript>();
						component.enabled = true;
						component.Prompt.enabled = true;
						Student.Bento.SetActive(value: true);
						Student.Bento.transform.parent = Student.transform;
						if (Student.Male)
						{
							Student.Bento.transform.localPosition = new Vector3(0f, 0.4266666f, -0.075f);
							if (Student.Club == ClubType.Delinquent)
							{
								Student.Bento.transform.localPosition += new Vector3(0f, 0.0498334f, -0.07956f);
							}
						}
						else
						{
							Student.Bento.transform.localPosition = new Vector3(0f, 0.461f, -0.075f);
							if (!Student.StudentManager.Eighties && Student.StudentID == 12)
							{
								Debug.Log("Moving Amai's bento back a bit more.");
								Student.Bento.transform.localPosition = new Vector3(0f, 0.501f, -0.2533333f);
							}
						}
						Student.Bento.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
						Student.Bento.transform.parent = null;
					}
					if (BangSnap)
					{
						Student.Yandere.NotificationManager.CustomText = Student.Name + " heard a sound.";
					}
					else
					{
						Student.Yandere.NotificationManager.CustomText = Student.Name + " heard a giggle.";
					}
					Student.Yandere.NotificationManager.DisplayNotification(NotificationType.Custom);
					Student.CuriosityPhase = 0;
					Student.CuriosityTimer = 0f;
				}
				Distracted = true;
			}
			else
			{
				if (Student.YandereVisible)
				{
					Debug.Log("YandereVisible was true.");
				}
				if (Student.Alarmed)
				{
					Debug.Log("Alarmed was true.");
				}
				if (Student.Distracted)
				{
					Debug.Log("Distracted was true.");
				}
				if (Student.Wet)
				{
					Debug.Log("Wet was true.");
				}
				if (Student.Slave)
				{
					Debug.Log("Slave was true.");
				}
				if (Student.WitnessedMurder)
				{
					Debug.Log("WitnessedMurder was true.");
				}
				if (Student.WitnessedCorpse)
				{
					Debug.Log("WitnessedCorpse was true.");
				}
				if (Student.Investigating)
				{
					Debug.Log("Investigating was true.");
				}
				if (Student.InEvent)
				{
					Debug.Log("InEvent was true.");
				}
				if (Student.Following)
				{
					Debug.Log("Following was true.");
				}
				if (Student.Confessing)
				{
					Debug.Log("Confessing was true.");
				}
				if (Student.Meeting)
				{
					Debug.Log("Meeting was true.");
				}
				if (Student.TurnOffRadio)
				{
					Debug.Log("TurnOffRadio was true.");
				}
				if (Student.Fleeing)
				{
					Debug.Log("Fleeing was true.");
				}
				if (Student.Distracting)
				{
					Debug.Log("Distracting was true.");
				}
				if (Student.GoAway)
				{
					Debug.Log("GoAway was true.");
				}
				if (Student.FocusOnYandere)
				{
					Debug.Log("FocusOnYandere was true.");
				}
				if (StudentIsBusy)
				{
					Debug.Log("StudentIsBusy was true.");
				}
				if (Student.MyBento.Tampered)
				{
					Debug.Log("MyBento.Tampered was true.");
				}
				if (Student.Headache)
				{
					Debug.Log("Headache was true.");
				}
				if (Student.Routine)
				{
					Debug.Log("Routine was true.");
				}
				if (Student.Indoors)
				{
					Debug.Log("Indoors was true.");
				}
				if (Student.VisitSenpaiDesk)
				{
					Debug.Log("VisitSenpaiDesk was true.");
				}
				if (Student.InEvent || Student.Restless)
				{
					Student.Yandere.NotificationManager.CustomText = Student.Name + " is in an event right now.";
					Student.Yandere.NotificationManager.DisplayNotification(NotificationType.Custom);
				}
				if (BangSnap)
				{
					Student.Yandere.NotificationManager.CustomText = Student.Name + " ignored a sound.";
				}
				else
				{
					Student.Yandere.NotificationManager.CustomText = Student.Name + " ignored a giggle.";
				}
				Student.Yandere.NotificationManager.DisplayNotification(NotificationType.Custom);
			}
		}
		else
		{
			Debug.Log("...but their Giggle was not null.");
		}
	}
}
