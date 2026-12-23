using JetBrains.Annotations;
using Mod;
using Mod.XMAP;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.Networking;

public class ModFunc : IActionListener
{
    private static readonly ModFunc Instance = new();

    public static string homeUrl = "Con Cho Huy An Cut";

   // public static string ipString = "74-55-43-5C-16-08-0C-08-02-17-04-0B-03-17-04-09-05-17-04-0D-04-03-05-0E-05-0F-0C-09-1A-7B-5A-4C-53-19-04-03-07-0D-18-0B-04-0C-18-0B-06-0A-18-0B-02-0B-0C-0A-01-0A-01-03-06-15-74-55-43-5C-16-0A-0C-08-02-17-04-0B-03-17-04-09-05-17-04-0D-04-03-05-0E-05-01-0C-09-1A-7B-5A-4C-53-19-62-7C-65-6D-0C-08-02-17-04-0B-03-17-04-09-05-17-04-0D-04-03-05-01-03-00-0C-09-1A-09-1A-09";

  /*  public static string ipString = Decrypt("勂勞勩劢勋勄劲勩勀勛劶务劽勛劺勪势勄劥勪劾劵劾勦劾勛勂勪勀勛劾劤劾勫勊劧劾労勩労勓効勇勝劺劵劺劧劾勅勂勦劾勛劺劢劽勛劺勨劾勪劥勪势劵劺劧劾勫勔勫势勫勠勨劽劶劻勤動勈勆勘劾勫勠勩势労劥勪劾勛勆勦劾勛劲勫劽勛劺务劾勛勠勫势勫劾劥勀勛劲勤勂勞勩劢勋勄劳勆勃勇势勆勀勛劶务劽勛劺勪势勄劥勪劾劵劾勦劾勛勂勪勀勛劾劥势勅勜劧劾労勨勨劽劵劲劮", 742001);
    //protected static string IP = "Ngọc Rồng Hà Nội:14.225.213.148:8888:0,0,0";
    public static string Decrypt(string encryptedText, int key)
    {
        StringBuilder stringBuilder = new StringBuilder();
        foreach (char c in encryptedText)
        {
            stringBuilder.Append((char)(c - key));
        }

        byte[] bytes = Convert.FromBase64String(stringBuilder.ToString());
        return Encoding.UTF8.GetString(bytes);
    }*/

    // For debug only
    private static bool isDebugEnable = false;

    private static long lastTimeLog = 0;

    public bool canUpdate = false;

    private long lastAutoAttack = 0;

    public bool isAutoSkill = false;

    private bool isUsingAutoSkill = false;

    private long lastAutoSkill = 0;

    private readonly List<Skill> listSkillsAuto = new();

    public List<ItemAuto> listItemAuto = new();

    public static bool notifBoss = true;

    private bool lineToBoss;

    private bool focusBoss = false;

    private bool focusBossReverse = false;

    private long lastFocusBoss;

    public bool hasPinnedChar = false;

    public int pinnedCharId = 0;

    public string pinnedCharName = string.Empty;

    private long lastMovePinnedChar = 0;

    public bool isKSBoss = false;

    public bool isKSBossBangSkill1 = false;

    public bool isSmartKSBoss = true;

    public bool showKSBossHud = true;

    public long hpKSBoss = 0;

    public int hpKSBossPercent = 0;

    public int ksBufferOverrideMs = -1; // -1 = Auto dynamic (50ms - 150ms in danger zone)

    public int ksExtraDelayMs = 0;      // Manual calibration offset for server combat tick

    private long lastKSBoss = 0;

    private long lastKSBossStagger = 0;

    private long lastKSBossPreCastMove = 0;

    private long lastRequestBossHP = 0;

    private bool isExecutingKSBoss = false;

    private int lastServerSelectedSkillId = -1;

    private int ksPreSelectedSkillId = -1;

    public enum KSBossPhase
    {
        Idle = 0,
        Tracking = 1,
        PreCast = 2,
        Execute = 3
    }

    private struct BossDamageSample
    {
        public long timeMs;
        public long hpAfter;
        public long damage;
        public int attackerId;
        public bool isCrit;
    }

    private struct RivalBurstWarning
    {
        public int playerId;
        public short skillId;
        public long expectedImpactMs;
    }

    public KSBossPhase ksBossPhase = KSBossPhase.Idle;

    private int trackedBossCharId = 0;

    private long trackedBossLastHp = 0;

    private long trackedBossMaxHp = 0;

    private long trackedBossLastHpTimeMs = 0;

    private long trackedBossLastDropTimeMs = 0;

    private long ksPreCastHoldUntilMs = 0;

    private long maxObservedBossHit = 0;

    private long myMeasuredSkillDamage = 0;

    private readonly List<BossDamageSample> bossDamageSamples = new();

    private readonly List<RivalBurstWarning> rivalBurstWarnings = new();

    private readonly HashSet<int> recentBossAttackers = new();

    // Real-time Ping / Jitter estimator (RFC 6298 SRTT / RTTVAR)
    private double estimatedPingMs = 60.0;

    private double estimatedPingJitterMs = 15.0;

    private bool hasMeasuredPing = false;

    private long pendingInfoPingSentMs = 0;

    private long pendingAttackPingSentMs = 0;

    // Live telemetry snapshot for HUD & diagnostics
    private double lastDpsSlow = 0.0;

    private double lastDpsFast = 0.0;

    private double lastDpsEffective = 0.0;

    private double lastDpsAccel = 0.0;

    private double lastBurstRatio = 1.0;

    private double lastSafetyMultiplier = 1.0;

    private double lastTtkZeroMs = double.PositiveInfinity;

    private double lastTtkExecMs = double.PositiveInfinity;

    private double lastTDelaySkillMs = 50.0;

    private double lastTBufferMs = 0.0;

    private double lastTCastRealMs = 80.0;

    private long lastDeadReckonedHp = 0;

    private long lastEstimatedMyDmg = 0;

    private int lastActiveAttackersCount = 0;

    private bool lastHasImminentRivalUlt = false;

    private bool lastInDangerZone = false;

    public static MyVector bossNotif = new();

    public static MyVector bossList = new();

    public static void ResetBossList()
    {
        bossList.removeAllElements();
        bossNotif.removeAllElements();
        BossHistory.Clear();
        Panel.bossSelect = -1;
    }

    private long lastUpdateZones = 0;

    public bool isUpdateZones = false;

    public bool userOpenZones = false;

    public bool showCharsInMap = true;

    public MyVector charsInMap = new();

    public bool showInfoMap = false;

    public bool showInfoMe = false;

    private long lastUpdateInfoMe = 0;

    public bool autoAttack = false;

    public bool autoWakeUp = false;

    public long lastAutoWakeUp = 0;

    public bool isAutoPhaLe = false;

    public Item itemPhale;

    public int maxPhale = -1;

    public int currPhale = -1;

    public static bool isAutoLogin = false;

    public static AutoLogin autoLogin;

    public bool isAutoVQMM = false;

    public bool isOpenThuongDe = false;

    public bool isCollectAll = false;

    public bool isPaintThuongDe = false;

    public long lastVQMM;

    public bool isShowButton = true;

    public bool isIntroOff = false;

    public bool isHighFps;

    private int paramIntrinsic = -1;

    public string curSelectIntrinsic = "";

    public static string strAddAutoItem = "Thêm vào\nAutoItem";

    public static string strRemoveAutoItem = "Xoá khỏi\nAutoItem";

    public static string strTeleportTo = "Dịch\nchuyển tới";

    public static string strAutoBuy = "Mua 20 lần";

    public static string strChooseIntrinsic = "Chọn chỉ số";

    public static string strInCrease = "Tăng\ntới\nmức";

    public static string[] strPointTypes = { "HP", "MP", "Sức Đánh", "Giáp", "Chí mạng" };

    public static string strAccManager = "Q.L.T.K";

    public static string strModFunc = "Chức Năng MOD";

    public static string strUpdateZones = "Cập Nhật Khu";

    public static string strCharsInMap = "Nhân Vật Trong Khu";

    public static string strInfoMe = "Thông Tin Bản Thân";

    public static string strAutoPhaLe = "Tự Động Pha Lê Hóa";

    public static string strAutoVQMM = "Tự Động VQMM";

    public static string strAutoWakeUp = "Tự Động Hồi Sinh";

    public static string strAutoLogin = "Tự Động Đăng Nhập";

    public static string strShowButton = "Hiện Nút Trợ Năng";

    public static string strIntroOff = "Tắt Intro";

    public static string strHighFps = "FPS Cao";

    public static string strBossHistory = "Lịch Sử BOSS";

    public static string strPlayerInfo = "Thông Tin Player";

    public static string strClickToChat = " [Ấn để chat]";

    public static string strPet2 = "Người iuu";

    public static string strUseForPet2 = "Sử dụng\ncho\nNg.iuu";

    public MyVector listNotifTichXanh = new();

    private bool startChat = false;

    private int xNotif;

    private long lastUpdateNotif;

    public bool isPeanPet = false;

    private long lastPeanPet = 0;

    public static int indexAutoPoint = -1;

    public static int pointIncrease = 0;

    public static bool autoPointForPet = false;

    private static int modKeyPosX;

    private static int modKeyPosY;

    public static Command cmdAccManager;

    public static bool isOpenAccMAnager = false;

    public static List<Account> accounts = new();

    public List<Command> cmdsChooseAcc = new();

    public List<Command> cmdsDelAcc = new();

    public static Command cmdCloseAccManager;

    public static bool startAutoItem = false;

    private static bool isAutoChat = false;

    private static string textAutoChat = string.Empty;

    private static bool isAutoChatTG = false;

    private static string textAutoChatTG = string.Empty;

    private long lastAutoChat = 0;

    private long lastAutoChatTG = 0;

    public static string ipServer = "Đổi IP";

    public static bool userOpenPet = false;

    public static bool isLockFocus = false;

    private long lastUpdateFPS;

    private static int lastFps;

    public static Image[] ticks = new Image[20];
    private static Image logo = new Image();
    private static Image[] logos = new Image[60];

    public static Image imgLogoBig = null;

    public static Image imgBg = null;

    public static bool isReadInt = true;

    public static int musicCount = 0;

    public static bool loadedMusic = false;

    public static bool isPlayingMusic = false;

    public static List<AudioClip> musics = new();

    public static ModFunc GI()
    {
        return Instance ?? new();
    }

    public void AddBossToList(ShowBoss boss)
    {
        if (boss == null)
            return;

        for (int i = 0; i < bossList.size(); i++)
        {
            ShowBoss existingBoss = (ShowBoss)bossList.elementAt(i);
            if (existingBoss != null && string.Equals(existingBoss.nameBoss, boss.nameBoss, StringComparison.OrdinalIgnoreCase))
            {
                existingBoss.isDead = false;
                existingBoss.time = boss.time;
                existingBoss.appearedAt = boss.appearedAt;
                existingBoss.mapName = boss.mapName;
                existingBoss.mapID = boss.mapID;
                existingBoss.zoneID = boss.zoneID;
                existingBoss.killer = "Chưa có thông tin";
                existingBoss.diedAt = null;
                existingBoss.deathMessage = "";
                return;
            }
        }

        bossList.addElement(boss);
    }

        public void StartBossSearch(ShowBoss boss)
        {
            if (boss == null)
                return;

            GameScr.info1.addInfo("Đang dò boss " + boss.nameBoss + " tại map " + boss.mapName, 0);
            // Di chuyển đến map boss
            XmapController.StartRunToMapId(boss.mapID);
        }

    public void ShowBossHistory()
    {
        GameCanvas.panel.setTypeBoss();
        GameCanvas.panel.show();
    }

    public static void DoEncodeIp()
    {
        //Debug.Log(EncodeStringToByteArrayString("Blue 1:14.225.203.242:3736:0,Blue 2:14.225.203.242:3737:0,Blue 3:14.225.203.242:3738:0,Blue TEST:14.225.203.242:3859:0,0,0", "69"));
    }

    public void OpenMenu()
    {
        MyVector myVector = new();
        myVector.addElement(new Command("Bản đồ", 883)); // Xong
        myVector.addElement(new Command("Luyện tập", 45)); // Xong
        myVector.addElement(new Command("Nhặt đồ", 89));
        //myVector.addElement(new Command("Đậu thần", 14));
        myVector.addElement(new Command("Đệ tử", 16));
        myVector.addElement(new Command("BOSS", 32)); // Xong
        //myVector.addElement(new Command(Mod.doHoa, 15));
        //myVector.addElement(new Command("Up Yardrat", 30));
        myVector.addElement(new Command(isAutoSkill ? "Auto skill [Bật]" : "Auto skill", 105));
        myVector.addElement(new Command(isAutoBoMong ? "Auto Bò Mộng [Bật]" : "Auto Bò Mộng [Tắt]", 31)); // Xong
        myVector.addElement(new Command("Khác", 53));
        GameCanvas.menu.startAt(myVector, 4);
    }

    public bool UpdateKey(int key)
    {
        switch (key)
        {
            case 'z':
                NewBagUI.GI().OpenBag();
                break;
            case 'a':
                // LEFT
                MoveTo(Char.myCharz().cx - 100, Char.myCharz().cy);
                break;
            case 'w':
                // UP
                MoveTo(Char.myCharz().cx, Char.myCharz().cy - 100);
                break;
            case 's':
                // DOWN
                MoveTo(Char.myCharz().cx, Char.myCharz().cy + 100);
                break;
            case 'd':
                // RIGHT
                MoveTo(Char.myCharz().cx + 100, Char.myCharz().cy);
                break;
            case 'e':
                // Friend
                Service.gI().friend(0, -1);
                InfoDlg.showWait();
                break;
            case 'h':
                // Update khu
                GameScr.gI().onChatFromMe("ukhu", string.Empty);
                break;
            case 'u':
                // Auto attack
                perform(42, null);
                break;
            case 'x':
                OpenMenu();
                break;
            case 'f':
                UsePorata();
                break;
            case 'c':
                UseItem(194);
                break;
            case 'm':
                userOpenZones = true;
                Service.gI().openUIZone();
                break;
            case 't':
                UseItem(521);
                break;
            case 'n':
                PickMob.IsAutoPickItems = !PickMob.IsAutoPickItems;
                GameScr.info1.addInfo("Tự động nhặt: " + (PickMob.IsAutoPickItems ? "Bật" : "Tắt"), 0);
                break;
            case 'j':
                ManualXmap.GI().LoadMapLeft();
                break;
            case 'k':
                ManualXmap.GI().LoadMapCenter();
                break;
            case 'l':
                ManualXmap.GI().LoadMapRight();
                break;
            case 'g':
                if (Char.myCharz().charFocus != null)
                {
                    Service.gI().giaodich(0, Char.myCharz().charFocus.charID, -1, -1);
                    GameScr.info1.addInfo("Đã gửi lời mời giao dịch đến " + Char.myCharz().charFocus.cName, 0);
                }
                break;
            case 'i':
                TogglePinChar();
                break;
            default:
                return false;
        }
        return true;
    }

    public void LoadGame()
    {
        if (!loadedMusic)
        {
            InitMusic();
            loadedMusic = true;
        }
        Time.timeScale = 1.5f;
        listSkillsAuto.Clear();
        listItemAuto.Clear();
        int value = Rms.loadRMSInt("isHighFps");
        isHighFps = value == -1 || value == 1;
        ChangeFPSTarget();
        int vnVal = Rms.loadRMSInt("isVietnameseTelex");
        ChatTextField.isVietnameseTelex = vnVal == -1 || vnVal == 1;
    }

    public void MoveTo(int x, int y)
    {
        Char.myCharz().cx = x;
        Char.myCharz().cy = y;
        Service.gI().charMove();
        Char.myCharz().cx = x;
        Char.myCharz().cy = y + 1;
        Service.gI().charMove();
        Char.myCharz().cx = x;
        Char.myCharz().cy = y;
        Service.gI().charMove();
    }

    public void GotoNpc(int npcID)
    {
        for (int i = 0; i < GameScr.vNpc.size(); i++)
        {
            Npc npc = (Npc)GameScr.vNpc.elementAt(i);
            if (npc.template.npcTemplateId == npcID && Math.abs(npc.cx - Char.myCharz().cx) >= 50)
            {
                MoveTo(npc.cx, npc.cy - 1);
                Char.myCharz().FocusManualTo(npc);
                return;
            }
        }
    }

    public int FindItemIndex(int idItem)
    {
        if (Char.myCharz().arrItemBag == null)
        {
            return -1;
        }
        for (int i = 0; i < Char.myCharz().arrItemBag.Length; i++)
        {
            if (Char.myCharz().arrItemBag[i] != null && Char.myCharz().arrItemBag[i].template.id == idItem)
            {
                return Char.myCharz().arrItemBag[i].indexUI;
            }
        }
        return -1;
    }

    private void AttackChar()
    {
        try
        {
            MyVector myVector = new();
            myVector.addElement(Char.myCharz().charFocus);
            Service.gI().sendPlayerAttack(new MyVector(), myVector, 2);
        }
        catch
        {
        }
    }

    public void AttackMob(Mob mob)
    {
        try
        {
            MyVector myVector = new();
            myVector.addElement(mob);
            Service.gI().sendPlayerAttack(myVector, new MyVector(), 1);
        }
        catch
        {
        }
    }

    public void AutoAttack()
    {
        if (IsKSBossBlockingAutoSkill()) return;

        Char @char = Char.myCharz();
        if (!Char.isLoadingMap
            && !@char.stone
            && !@char.meDead
            && @char.statusMe != 14
            && @char.statusMe != 5
            && @char.myskill.template.type == 1
            && @char.myskill.template.id != 10
            && @char.myskill.template.id != 11
            && !@char.myskill.paintCanNotUseSkill)
        {
            if (mSystem.currentTimeMillis() - lastAutoAttack > 500)
            {
                if (GameScr.gI().isMeCanAttackMob(@char.mobFocus) && Res.abs(@char.mobFocus.xFirst - @char.cx) < @char.myskill.dx * 2)
                {
                    AttackMob(@char.mobFocus);
                    SetUsedSkill(@char.myskill);
                }
                else if (@char.isMeCanAttackOtherPlayer(@char.charFocus) && Res.abs(@char.charFocus.cx - @char.cx) < @char.myskill.dx * 2)
                {
                    AttackChar();
                    SetUsedSkill(@char.myskill);
                }
                lastAutoAttack = mSystem.currentTimeMillis();
            }
        }
    }

    public void SetUsedSkill(Skill skill)
    {
        skill.paintCanNotUseSkill = true;
        skill.lastTimeUseThisSkill = mSystem.currentTimeMillis();
    }

    private bool IsSkillAutoSelected(int templateId)
    {
        for (int i = 0; i < listSkillsAuto.Count; i++)
        {
            if (listSkillsAuto[i] != null && listSkillsAuto[i].template != null && listSkillsAuto[i].template.id == templateId)
            {
                return true;
            }
        }
        return false;
    }

    private Skill GetLiveSkillById(int templateId)
    {
        for (int i = 0; i < Char.myCharz().vSkill.size(); i++)
        {
            Skill s = (Skill)Char.myCharz().vSkill.elementAt(i);
            if (s != null && s.template != null && s.template.id == templateId)
            {
                return s;
            }
        }
        return null;
    }

    public void UseSkillAuto(bool forceImmediate = false)
    {
        if (isUsingAutoSkill || !isAutoSkill || listSkillsAuto.Count == 0 || IsKSBossBlockingAutoSkill()) return;

        Char @char = Char.myCharz();
        if (Char.isLoadingMap || @char.stone || @char.meDead || @char.statusMe == 14 || @char.statusMe == 5 || @char.isFreez)
        {
            return;
        }

        long now = mSystem.currentTimeMillis();
        if (!forceImmediate && now - lastAutoSkill < 15L) return;
        lastAutoSkill = now;

        isUsingAutoSkill = true;
        try
        {
            Skill oldSkill = @char.myskill;
            bool hasTargetMob = @char.mobFocus != null && GameScr.gI().isMeCanAttackMob(@char.mobFocus);
            bool hasTargetChar = @char.charFocus != null && @char.isMeCanAttackOtherPlayer(@char.charFocus);
            int lastSentSkillId = (oldSkill != null && oldSkill.template != null) ? oldSkill.template.id : -1;
            bool usedAny = false;

            for (int i = 0; i < listSkillsAuto.Count; i++)
            {
                Skill saved = listSkillsAuto[i];
                if (saved == null || saved.template == null) continue;

                Skill liveSkill = GetLiveSkillById(saved.template.id);
                if (liveSkill == null || liveSkill.template == null) continue;

                if (now - liveSkill.lastTimeUseThisSkill < liveSkill.coolDown || liveSkill.paintCanNotUseSkill)
                {
                    continue;
                }

                long manaNeed = (liveSkill.template.manaUseType == 1)
                    ? (@char.cMPFull * liveSkill.manaUse / 100)
                    : liveSkill.manaUse;
                if (@char.cMP < manaNeed) continue;

                int id = liveSkill.template.id;
                if (id == 6 || id == 8 || id == 12 || id == 13 || id == 14 || id == 19 || id == 21 || id == 27 || liveSkill.template.type == 3 || liveSkill.template.type == 2)
                {
                    if (lastSentSkillId != id)
                    {
                        Service.gI().selectSkill(liveSkill.template.id);
                        lastSentSkillId = id;
                    }
                    @char.myskill = liveSkill;
                    if (id == 6)
                    {
                        Service.gI().skill_not_focus(0);
                    }
                    else if (id == 8)
                    {
                        Service.gI().skill_not_focus(1);
                    }
                    else if (id == 12)
                    {
                        Service.gI().skill_not_focus(8);
                    }
                    else if (id == 13)
                    {
                        Service.gI().skill_not_focus(6);
                    }
                    else if (id == 14)
                    {
                        Service.gI().skill_not_focus(7);
                    }
                    else if (id == 19)
                    {
                        Service.gI().skill_not_focus(9);
                    }
                    else if (id == 21)
                    {
                        Service.gI().skill_not_focus(10);
                    }
                    else
                    {
                        GameScr.gI().doUseSkill(liveSkill, true);
                    }
                    SetUsedSkill(liveSkill);
                    usedAny = true;
                }
                else if (hasTargetMob || hasTargetChar)
                {
                    if (hasTargetMob && Res.abs(@char.mobFocus.x - @char.cx) <= liveSkill.dx * 2 + 100)
                    {
                        if (lastSentSkillId != id)
                        {
                            Service.gI().selectSkill(liveSkill.template.id);
                            lastSentSkillId = id;
                        }
                        @char.myskill = liveSkill;
                        if (id == 10 || id == 11)
                        {
                            Service.gI().skill_not_focus(4);
                        }
                        AttackMob(@char.mobFocus);
                        SetUsedSkill(liveSkill);
                        usedAny = true;
                    }
                    else if (hasTargetChar && Res.abs(@char.charFocus.cx - @char.cx) <= liveSkill.dx * 2 + 100)
                    {
                        if (lastSentSkillId != id)
                        {
                            Service.gI().selectSkill(liveSkill.template.id);
                            lastSentSkillId = id;
                        }
                        @char.myskill = liveSkill;
                        if (id == 10 || id == 11)
                        {
                            Service.gI().skill_not_focus(4);
                        }
                        AttackChar();
                        SetUsedSkill(liveSkill);
                        usedAny = true;
                    }
                }
            }

            if (usedAny && oldSkill != null && oldSkill.template != null)
            {
                if (lastSentSkillId != oldSkill.template.id)
                {
                    Service.gI().selectSkill(oldSkill.template.id);
                }
                @char.myskill = oldSkill;
            }
        }
        finally
        {
            isUsingAutoSkill = false;
        }
    }

    public void UsePorata()
    {
        int[] ids = new int[] { 454, 921, 2064, 2113, 1324 };
        foreach (int num in ids)
        {
            int index = FindItemIndex(num);
            if (index != -1)
            {
                Service.gI().useItem(0, 1, (sbyte)index, -1);
                Service.gI().petStatus(3);
                return;
            }
        }
        GameScr.info1.addInfo("Bạn không có bông tai", 0);
    }

    public Char GetPinnedCharInZone()
    {
        if (!hasPinnedChar) return null;
        for (int i = 0; i < GameScr.vCharInMap.size(); i++)
        {
            Char @char = (Char)GameScr.vCharInMap.elementAt(i);
            if (@char != null && @char.charID == pinnedCharId)
            {
                return @char;
            }
        }
        return null;
    }

    private void MoveToPinnedTarget(Char target)
    {
        if (target == null || Char.isLoadingMap || IsKSBossHoldingForLastHit()) return;
        Char me = Char.myCharz();
        if (me.cHP <= 0 || me.statusMe == 14 || target.cHP <= 0 || target.statusMe == 14) return;
        if (Math.abs(me.cx - target.cx) > 20 || Math.abs(me.cy - target.cy) > 20)
        {
            MoveTo(target.cx, target.cy);
            lastMovePinnedChar = mSystem.currentTimeMillis();
        }
    }

    public void TogglePinChar()
    {
        if (Char.myCharz().charFocus != null)
        {
            Char target = Char.myCharz().charFocus;
            if (hasPinnedChar && pinnedCharId == target.charID)
            {
                hasPinnedChar = false;
                pinnedCharId = 0;
                pinnedCharName = string.Empty;
                GameScr.info1.addInfo("Đã bỏ ghim: " + target.cName, 0);
            }
            else
            {
                hasPinnedChar = true;
                pinnedCharId = target.charID;
                pinnedCharName = target.cName;
                MoveToPinnedTarget(target);
                GameScr.info1.addInfo("Đã ghim & dịch tới: " + pinnedCharName + " (ID: " + pinnedCharId + ")", 0);
            }
        }
        else if (hasPinnedChar)
        {
            string oldName = string.IsNullOrEmpty(pinnedCharName) ? ("ID " + pinnedCharId) : (pinnedCharName + " (ID: " + pinnedCharId + ")");
            hasPinnedChar = false;
            pinnedCharId = 0;
            pinnedCharName = string.Empty;
            GameScr.info1.addInfo("Đã bỏ ghim: " + oldName, 0);
        }
        else
        {
            MyChatTextField(ChatTextField.gI(), "Nhập ID nhân vật/boss cần ghim", "ID");
            ChatTextField.gI().tfChat.setIputType(TField.INPUT_TYPE_ANY);
        }
    }

    public void SetPinnedCharById(string text)
    {
        if (int.TryParse(text.Trim(), out int id))
        {
            hasPinnedChar = true;
            pinnedCharId = id;
            Char found = GetPinnedCharInZone();
            pinnedCharName = found != null ? found.cName : ("ID " + id);
            if (found != null)
            {
                Char.myCharz().FocusManualTo(found);
                MoveToPinnedTarget(found);
            }
            GameScr.info1.addInfo("Đã ghim" + (found != null ? " & dịch tới: " : ": ") + pinnedCharName + " (ID: " + pinnedCharId + ")", 0);
        }
        else
        {
            GameScr.info1.addInfo("ID không hợp lệ!", 0);
        }
    }

    public void UpdatePinnedCharFocus()
    {
        if (!hasPinnedChar || Char.isLoadingMap) return;
        Char pinned = GetPinnedCharInZone();
        if (pinned != null && pinned.cHP > 0 && pinned.statusMe != 14)
        {
            pinnedCharName = pinned.cName;
            if (Char.myCharz().npcFocus == null)
            {
                if (Char.myCharz().charFocus != pinned)
                {
                    Char.myCharz().FocusManualTo(pinned);
                }
                if (mSystem.currentTimeMillis() - lastMovePinnedChar >= 500L)
                {
                    MoveToPinnedTarget(pinned);
                }
            }
        }
    }

    public void AutoFocusBoss()
    {
        bool holdingPosition = IsKSBossHoldingForLastHit();
        Char pinned = GetPinnedCharInZone();
        if (pinned != null && pinned.cHP > 0 && pinned.statusMe != 14)
        {
            Char.myCharz().FocusManualTo(pinned);
            if (!holdingPosition && !Char.isLoadingMap && Char.myCharz().cHP > 0 && Char.myCharz().statusMe != 14 &&
                (Math.abs(Char.myCharz().cx - pinned.cx) > 20 || Math.abs(Char.myCharz().cy - pinned.cy) > 20))
            {
                MoveTo(pinned.cx, pinned.cy);
            }
            return;
        }
        int count = GameScr.vCharInMap.size();
        int start = focusBossReverse ? (count - 1) : 0;
        int end = focusBossReverse ? -1 : count;
        int step = focusBossReverse ? -1 : 1;
        for (int i = start; i != end; i += step)
        {
            Char @char = (Char)GameScr.vCharInMap.elementAt(i);
            if (@char != null && @char.charID < 0 && @char.cTypePk == 5 && !@char.cName.StartsWith("Đ") && @char.statusMe != 14 && (@char.cHP > 0 || @char.cHPFull == 0))
            {
                Char.myCharz().FocusManualTo(@char);
                if (!holdingPosition && !Char.isLoadingMap && Char.myCharz().cHP > 0 && Char.myCharz().statusMe != 14 &&
                    (Math.abs(Char.myCharz().cx - @char.cx) > 20 || Math.abs(Char.myCharz().cy - @char.cy) > 20))
                {
                    MoveTo(@char.cx, @char.cy);
                }
                return;
            }
        }
    }

    public string GetKSBossThresholdText()
    {
        if (hpKSBoss > 0)
        {
            return "HP <= " + NinjaUtil.getMoneys(hpKSBoss);
        }
        if (hpKSBossPercent > 0)
        {
            return "HP <= " + hpKSBossPercent + "%";
        }
        return "Đánh luôn";
    }

    public void SetHPKSBoss(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            GameScr.info1.addInfo("Mức HP KS Boss không hợp lệ!", 0);
            return;
        }
        string raw = text.Trim().ToLower().Replace(".", "").Replace(",", "");
        if (raw == "0")
        {
            hpKSBoss = 0;
            hpKSBossPercent = 0;
            GameScr.info1.addInfo("HP KS Boss: Đánh luôn không chờ ngưỡng HP", 0);
            return;
        }
        if (raw.EndsWith("%"))
        {
            if (int.TryParse(raw.Substring(0, raw.Length - 1).Trim(), out int pct) && pct > 0 && pct <= 100)
            {
                hpKSBoss = 0;
                hpKSBossPercent = pct;
                GameScr.info1.addInfo("KS Boss khi HP Boss <= " + hpKSBossPercent + "%", 0);
                return;
            }
        }
        else
        {
            long multiplier = 1;
            if (raw.EndsWith("k"))
            {
                multiplier = 1000L;
                raw = raw.Substring(0, raw.Length - 1).Trim();
            }
            else if (raw.EndsWith("m"))
            {
                multiplier = 1000000L;
                raw = raw.Substring(0, raw.Length - 1).Trim();
            }
            else if (raw.EndsWith("b"))
            {
                multiplier = 1000000000L;
                raw = raw.Substring(0, raw.Length - 1).Trim();
            }
            if (long.TryParse(raw, out long hpVal) && hpVal >= 0)
            {
                hpKSBossPercent = 0;
                hpKSBoss = hpVal * multiplier;
                GameScr.info1.addInfo("HP Boss khi đạt <= " + NinjaUtil.getMoneys(hpKSBoss) + " sẽ tự động KS", 0);
                return;
            }
        }
        GameScr.info1.addInfo("Sai định dạng! VD: hpboss 5000000, hpboss 50m, hpboss 10%, hpboss 0", 0);
    }

    private Skill GetSkillAtSlot(int slotIndex)
    {
        Skill[] slots = (GameCanvas.isTouch && !Main.isPC) ? GameScr.onScreenSkill : GameScr.keySkill;
        if (slots != null && slotIndex >= 0 && slotIndex < slots.Length && slots[slotIndex] != null)
        {
            Skill live = GetLiveSkillById(slots[slotIndex].template.id);
            if (live != null) return live;
            return slots[slotIndex];
        }
        if (Char.myCharz().vSkill != null && Char.myCharz().vSkill.size() > slotIndex)
        {
            return (Skill)Char.myCharz().vSkill.elementAt(slotIndex);
        }
        return null;
    }

    private Skill GetNormalPunchSkill()
    {
        if (Char.myCharz().vSkill != null)
        {
            for (int i = 0; i < Char.myCharz().vSkill.size(); i++)
            {
                Skill s = (Skill)Char.myCharz().vSkill.elementAt(i);
                if (s != null && s.template != null && (s.template.id == 0 || s.template.id == 2 || s.template.id == 4))
                {
                    return s;
                }
            }
        }
        return GetSkillAtSlot(0);
    }

    #region Smart Last-Hit Engine (Anti-Trap A & B + Crowd Prediction)

    public bool IsKSBossHoldingForLastHit()
    {
        if ((!isKSBoss && !isKSBossBangSkill1) || !isSmartKSBoss)
        {
            return false;
        }
        return ksBossPhase == KSBossPhase.PreCast || ksBossPhase == KSBossPhase.Execute;
    }

    public bool IsKSBossBlockingAutoSkill()
    {
        return isExecutingKSBoss || IsKSBossHoldingForLastHit();
    }

    public void OnServerSkillSelected(int skillTemplateId)
    {
        lastServerSelectedSkillId = skillTemplateId;
    }

    public void OnRequestPlayerInfoSent()
    {
        if (pendingInfoPingSentMs == 0)
        {
            pendingInfoPingSentMs = mSystem.currentTimeMillis();
        }
    }

    public void OnReceivePlayerInfoPing()
    {
        if (pendingInfoPingSentMs > 0)
        {
            long rtt = mSystem.currentTimeMillis() - pendingInfoPingSentMs;
            pendingInfoPingSentMs = 0;
            RecordPingSample(rtt);
        }
    }

    public void OnPlayerAttackPacketSent()
    {
        pendingAttackPingSentMs = mSystem.currentTimeMillis();
    }

    public void OnMyAttackHitReceived(Char target, long damage, bool isCrit)
    {
        long now = mSystem.currentTimeMillis();
        if (pendingAttackPingSentMs > 0)
        {
            long rtt = now - pendingAttackPingSentMs;
            pendingAttackPingSentMs = 0;
            RecordPingSample(rtt);
        }

        if (target == null || damage <= 0) return;
        if (trackedBossCharId != 0 && target.charID != trackedBossCharId) return;

        // Learn our real non-crit damage against this specific boss (auto-accounts for armor & boss dmg cap)
        long normalizedNonCrit = isCrit ? System.Math.Max(1L, damage / 2L) : damage;
        if (myMeasuredSkillDamage <= 0)
        {
            myMeasuredSkillDamage = normalizedNonCrit;
        }
        else if (normalizedNonCrit < myMeasuredSkillDamage)
        {
            // Conservative bias toward lower bound so we never fire too early on a lucky crit
            myMeasuredSkillDamage = (long)(myMeasuredSkillDamage * 0.45 + normalizedNonCrit * 0.55);
        }
        else
        {
            myMeasuredSkillDamage = (long)(myMeasuredSkillDamage * 0.75 + normalizedNonCrit * 0.25);
        }
    }

    private void RecordPingSample(long rttMs)
    {
        if (rttMs < 5L || rttMs > 1500L) return;
        double sample = rttMs;
        if (!hasMeasuredPing)
        {
            estimatedPingMs = sample;
            estimatedPingJitterMs = System.Math.Min(40.0, sample * 0.25);
            hasMeasuredPing = true;
        }
        else
        {
            double diff = System.Math.Abs(sample - estimatedPingMs);
            estimatedPingJitterMs = estimatedPingJitterMs * 0.75 + diff * 0.25;
            estimatedPingMs = estimatedPingMs * 0.75 + sample * 0.25;
        }
    }

    public void OnRivalBurstSkillDetected(int playerId, short skillId, int durationMs)
    {
        if ((!isKSBoss && !isKSBossBangSkill1) || !isSmartKSBoss) return;
        if (playerId == Char.myCharz().charID) return;

        long now = mSystem.currentTimeMillis();
        int clampedDuration = durationMs;
        if (clampedDuration < 100) clampedDuration = 100;
        if (clampedDuration > 10000) clampedDuration = 10000;

        long impactTime = now + clampedDuration;
        for (int i = 0; i < rivalBurstWarnings.Count; i++)
        {
            if (rivalBurstWarnings[i].playerId == playerId)
            {
                RivalBurstWarning w = rivalBurstWarnings[i];
                w.skillId = skillId;
                w.expectedImpactMs = impactTime;
                rivalBurstWarnings[i] = w;
                return;
            }
        }
        rivalBurstWarnings.Add(new RivalBurstWarning
        {
            playerId = playerId,
            skillId = skillId,
            expectedImpactMs = impactTime
        });
    }

    public void OnRivalBurstSkillCancelled(int playerId)
    {
        for (int i = rivalBurstWarnings.Count - 1; i >= 0; i--)
        {
            if (rivalBurstWarnings[i].playerId == playerId)
            {
                rivalBurstWarnings.RemoveAt(i);
            }
        }
    }

    private bool HasImminentRivalBurst(Char boss, long now, long horizonMs)
    {
        bool imminent = false;
        for (int i = rivalBurstWarnings.Count - 1; i >= 0; i--)
        {
            RivalBurstWarning w = rivalBurstWarnings[i];
            if (now > w.expectedImpactMs + 300L)
            {
                rivalBurstWarnings.RemoveAt(i);
                continue;
            }
            long remain = w.expectedImpactMs - now;
            if (remain <= horizonMs && remain >= -200L)
            {
                Char rival = GameScr.findCharInMap(w.playerId);
                if (rival == null || boss == null || Res.distance(rival.cx, rival.cy, boss.cx, boss.cy) <= 500)
                {
                    imminent = true;
                }
            }
        }
        return imminent;
    }

    public void ResetKSBossTracker()
    {
        ksBossPhase = KSBossPhase.Idle;
        trackedBossCharId = 0;
        trackedBossLastHp = 0;
        trackedBossMaxHp = 0;
        trackedBossLastHpTimeMs = 0;
        trackedBossLastDropTimeMs = 0;
        ksPreCastHoldUntilMs = 0;
        ksPreSelectedSkillId = -1;
        maxObservedBossHit = 0;
        myMeasuredSkillDamage = 0;
        bossDamageSamples.Clear();
        rivalBurstWarnings.Clear();
        recentBossAttackers.Clear();
        lastDpsSlow = 0.0;
        lastDpsFast = 0.0;
        lastDpsEffective = 0.0;
        lastDpsAccel = 0.0;
        lastBurstRatio = 1.0;
        lastSafetyMultiplier = 1.0;
        lastTtkZeroMs = double.PositiveInfinity;
        lastTtkExecMs = double.PositiveInfinity;
        lastTBufferMs = 0.0;
        lastDeadReckonedHp = 0;
        lastEstimatedMyDmg = 0;
        lastActiveAttackersCount = 0;
        lastHasImminentRivalUlt = false;
        lastInDangerZone = false;
    }

    public void OnBossDied(Char deadChar)
    {
        if (deadChar == null) return;
        if (trackedBossCharId != 0 && deadChar.charID == trackedBossCharId)
        {
            ResetKSBossTracker();
        }
    }

    public string GetKSBufferText()
    {
        if (ksBufferOverrideMs >= 0)
        {
            return ksBufferOverrideMs + "ms";
        }
        return "Auto (50-150ms)";
    }

    public void SetKSBuffer(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            GameScr.info1.addInfo("Sai định dạng T_buffer! VD: ksbuf auto hoặc ksbuf 100", 0);
            return;
        }
        string raw = text.Trim().ToLower().Replace("ms", "");
        if (raw == "auto" || raw == "-1")
        {
            ksBufferOverrideMs = -1;
            GameScr.info1.addInfo("T_buffer KS Boss: Auto động (50-150ms vùng nguy hiểm)", 0);
            return;
        }
        if (int.TryParse(raw, out int val) && val >= 0 && val <= 500)
        {
            ksBufferOverrideMs = val;
            GameScr.info1.addInfo("T_buffer KS Boss cố định: " + ksBufferOverrideMs + "ms", 0);
            return;
        }
        GameScr.info1.addInfo("Nhập từ 0 đến 500 (ms) hoặc 'auto'", 0);
    }

    public void SetKSExtraDelay(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            GameScr.info1.addInfo("Sai định dạng! VD: ksdelay 20 hoặc ksdelay 0", 0);
            return;
        }
        string raw = text.Trim().ToLower().Replace("ms", "");
        if (int.TryParse(raw, out int val) && val >= -150 && val <= 400)
        {
            ksExtraDelayMs = val;
            GameScr.info1.addInfo("Độ trễ bù skill KS Boss: " + ksExtraDelayMs + "ms", 0);
            return;
        }
        GameScr.info1.addInfo("Nhập từ -150 đến 400 (ms)", 0);
    }

    private bool IsValidBossForKS(Char c)
    {
        return c != null && c.charID < 0 && c.cTypePk == 5 && !string.IsNullOrEmpty(c.cName) && !c.cName.StartsWith("Đ") && c.cHP > 0 && c.statusMe != 14;
    }

    private Char FindBossToKS()
    {
        Char pinned = GetPinnedCharInZone();
        if (pinned != null && pinned.cHP > 0 && pinned.statusMe != 14 && (IsValidBossForKS(pinned) || Char.myCharz().isMeCanAttackOtherPlayer(pinned)))
        {
            return pinned;
        }

        if (IsValidBossForKS(Char.myCharz().charFocus))
        {
            return Char.myCharz().charFocus;
        }

        Char bestBoss = null;
        for (int i = 0; i < GameScr.vCharInMap.size(); i++)
        {
            Char c = (Char)GameScr.vCharInMap.elementAt(i);
            if (IsValidBossForKS(c))
            {
                if (bestBoss == null || c.cHP < bestBoss.cHP)
                {
                    bestBoss = c;
                }
            }
        }
        return bestBoss;
    }

    private bool IsBossHPReadyToKS(Char boss, long overrideHP = -1)
    {
        if (boss == null) return false;
        long checkHP = overrideHP >= 0 ? overrideHP : boss.cHP;
        if (checkHP <= 0) return false;
        if (hpKSBoss > 0)
        {
            return checkHP <= hpKSBoss;
        }
        if (hpKSBossPercent > 0 && boss.cHPFull > 0)
        {
            return checkHP <= boss.cHPFull * hpKSBossPercent / 100;
        }
        return true;
    }

    private bool IsSkillCooldownReady(Skill skill, long now)
    {
        if (skill == null || skill.template == null) return false;
        if (now - skill.lastTimeUseThisSkill < skill.coolDown) return false;
        skill.paintCanNotUseSkill = false;
        return true;
    }

    private long GetSkillManaNeed(Char @char, Skill skill)
    {
        if (@char == null || skill == null || skill.template == null) return 0;
        if (skill.template.manaUseType == 1)
        {
            return @char.cMPFull * skill.manaUse / 100L;
        }
        if (skill.template.manaUseType == 2)
        {
            return System.Math.Max(1L, skill.manaUse);
        }
        return skill.manaUse;
    }

    private bool IsPureNonDamageBuffSkill(Skill skill)
    {
        if (skill == null || skill.template == null) return true;
        int id = skill.template.id;
        // 6: TDHS, 7: Trị thương, 8: TTNL, 12: Đẻ trứng, 13: Biến khỉ, 19: Khiên NL, 21: Huýt sáo, 22: Thôi miên, 23: Trói
        return id == 6 || id == 7 || id == 8 || id == 12 || id == 13 || id == 19 || id == 21 || id == 22 || id == 23;
    }

    private double GetSkillCastDelayMs(Skill skill)
    {
        double baseDelay = 55.0;
        if (skill != null && skill.template != null)
        {
            int id = skill.template.id;
            if (id == 0 || id == 2 || id == 4)
            {
                baseDelay = 45.0; // Instant melee punch
            }
            else if (id == 10 || id == 11)
            {
                baseDelay = 110.0; // QCKK / Makankosappo
            }
            else if (id == 14)
            {
                baseDelay = 120.0; // Tự phát nổ
            }
            else if (skill.template.type == 4)
            {
                baseDelay = 115.0; // Special skills
            }
            else if (skill.template.type == 2 || skill.template.type == 3)
            {
                baseDelay = 85.0;
            }
            else
            {
                baseDelay = 60.0; // Kamejoko, Masenko, Antomic, Liên hoàn...
            }
        }
        double total = baseDelay + ksExtraDelayMs;
        return total < 10.0 ? 10.0 : total;
    }

    private double GetSkillDamageFactor(Skill skill)
    {
        if (skill == null) return 1.0;
        if (skill.damage > 0)
        {
            // In NRO Skill.damage is typically percentage multiplier (e.g. 100 = 100%, 240 = 240%)
            double factor = skill.damage / 100.0;
            if (factor < 0.5) factor = 0.5;
            if (factor > 6.0) factor = 6.0;
            return factor;
        }
        return 1.0;
    }

    private long EstimateMyConservativeDamage(Char @char, Char boss, Skill primarySkill)
    {
        if (@char == null || boss == null) return 0;

        long est;
        if (myMeasuredSkillDamage > 0)
        {
            // 85% of actual measured non-crit damage on this boss -> high confidence 1-shot guarantee
            est = (long)(myMeasuredSkillDamage * 0.85);
        }
        else
        {
            double rawEst = @char.cDamFull * GetSkillDamageFactor(primarySkill) * 0.50;
            est = (long)rawEst;
            long maxHpRef = boss.cHPFull > 0 ? boss.cHPFull : trackedBossMaxHp;
            if (maxHpRef > 0)
            {
                long unmeasuredCap = (long)(maxHpRef * 0.06);
                if (est > unmeasuredCap) est = unmeasuredCap;
            }
        }

        // Respect server-side boss damage cap if observed across hits
        if (maxObservedBossHit > 0 && est > maxObservedBossHit)
        {
            est = (long)(maxObservedBossHit * 0.90);
        }

        return est > 0 ? est : 0;
    }

    private List<Skill> GetOrderedKSBossSkills(Skill[] rawSkills)
    {
        List<Skill> attackSkills = new();
        List<Skill> fallbackSkills = new();
        if (rawSkills == null) return attackSkills;

        for (int i = 0; i < rawSkills.Length; i++)
        {
            Skill s = rawSkills[i];
            if (s == null || s.template == null) continue;
            bool dup = false;
            for (int j = 0; j < attackSkills.Count; j++)
            {
                if (attackSkills[j].template.id == s.template.id) { dup = true; break; }
            }
            if (!dup)
            {
                for (int j = 0; j < fallbackSkills.Count; j++)
                {
                    if (fallbackSkills[j].template.id == s.template.id) { dup = true; break; }
                }
            }
            if (dup) continue;

            if (isSmartKSBoss && rawSkills.Length > 1 && IsPureNonDamageBuffSkill(s))
            {
                fallbackSkills.Add(s);
            }
            else
            {
                attackSkills.Add(s);
            }
        }

        if (attackSkills.Count == 0)
        {
            return fallbackSkills;
        }

        // In 3-skill mode, prioritize highest-damage instant finishers first to maximize Kill Window
        if (attackSkills.Count > 1)
        {
            attackSkills.Sort((a, b) =>
            {
                int pa = GetSkillBurstPriority(a);
                int pb = GetSkillBurstPriority(b);
                if (pa != pb) return pb.CompareTo(pa);
                return b.damage.CompareTo(a.damage);
            });
        }
        return attackSkills;
    }

    private int GetSkillBurstPriority(Skill s)
    {
        if (s == null || s.template == null) return 0;
        int id = s.template.id;
        if (s.template.type == 1 && id != 10 && id != 11) return 3; // Instant direct attack (Kame, Masenko, Antomic, Liên hoàn, Đấm)
        if (id == 10 || id == 11 || id == 14 || s.template.type == 4) return 2; // High-burst specials
        return 1;
    }

    private static double ComputeKinematicTtkMs(double hp, double dps, double accel)
    {
        if (hp <= 0.0) return 0.0;
        if (dps <= 1.0) return double.PositiveInfinity;
        double sec;
        if (accel > 1.0)
        {
            // Solve hp = dps * t + 0.5 * accel * t^2  =>  t = (-dps + sqrt(dps^2 + 2 * accel * hp)) / accel
            double disc = dps * dps + 2.0 * accel * hp;
            sec = (-dps + System.Math.Sqrt(disc)) / accel;
        }
        else
        {
            sec = hp / dps;
        }
        return sec * 1000.0;
    }

    private void EnsureTrackingBoss(Char boss, long now)
    {
        if (boss == null) return;
        if (trackedBossCharId != boss.charID)
        {
            ResetKSBossTracker();
            trackedBossCharId = boss.charID;
            trackedBossLastHp = boss.cHP;
            trackedBossMaxHp = System.Math.Max(boss.cHPFull, boss.cHP);
            trackedBossLastHpTimeMs = now;
        }
        else
        {
            if (boss.cHPFull > trackedBossMaxHp)
            {
                trackedBossMaxHp = boss.cHPFull;
            }
            if (boss.cHP > trackedBossMaxHp)
            {
                trackedBossMaxHp = boss.cHP;
            }
        }
    }

    private void RecordBossHpSample(Char boss, long reportedHp, long hitDamage, int attackerId, bool isCrit, bool isAuthoritative, bool isPollSync, long now)
    {
        bool isNewBoss = (boss != null && trackedBossCharId != boss.charID);
        EnsureTrackingBoss(boss, now);
        if (isNewBoss && hitDamage > 0)
        {
            trackedBossLastHp = reportedHp + hitDamage;
        }

        if (hitDamage > maxObservedBossHit)
        {
            maxObservedBossHit = hitDamage;
        }

        if (trackedBossLastHp <= 0)
        {
            trackedBossLastHp = reportedHp;
            trackedBossLastHpTimeMs = now;
            return;
        }

        long delta = trackedBossLastHp - reportedHp;
        if (delta > 0)
        {
            // Monotonic HP decrease: record genuine damage drop without double-counting
            bossDamageSamples.Add(new BossDamageSample
            {
                timeMs = now,
                hpAfter = reportedHp,
                damage = delta,
                attackerId = attackerId,
                isCrit = isCrit
            });
            trackedBossLastHp = reportedHp;
            trackedBossLastHpTimeMs = now;
            trackedBossLastDropTimeMs = now;
        }
        else if (reportedHp > trackedBossLastHp)
        {
            // Ignore stale case-18 poll rollbacks right after recent damage hits
            bool isStalePollRollback = isPollSync && (now - trackedBossLastDropTimeMs < 600L);
            if (!isStalePollRollback && (isAuthoritative || (now - trackedBossLastDropTimeMs >= 1200L)))
            {
                trackedBossLastHp = reportedHp;
                trackedBossLastHpTimeMs = now;
            }
        }
        else if (attackerId >= 0 && hitDamage > 0)
        {
            // Same watermark HP (already deducted by earlier packet), still track attacker presence for crowd count
            bossDamageSamples.Add(new BossDamageSample
            {
                timeMs = now,
                hpAfter = trackedBossLastHp,
                damage = 0,
                attackerId = attackerId,
                isCrit = isCrit
            });
        }

        // Prune samples older than 4500ms
        long cutoff = now - 4500L;
        while (bossDamageSamples.Count > 0 && bossDamageSamples[0].timeMs < cutoff)
        {
            bossDamageSamples.RemoveAt(0);
        }
        if (bossDamageSamples.Count > 256)
        {
            bossDamageSamples.RemoveRange(0, bossDamageSamples.Count - 256);
        }
    }

    private void ClearAnimationLockForKS(Char me)
    {
        if (me == null) return;
        GameScr.gI().auto = 0;
        me.currentMovePoint = null;
        me.cvx = 0;
        me.cvy = 0;
        if (me.isCharge)
        {
            Service.gI().skill_not_focus(3);
            me.isCharge = false;
        }
        if (me.isFlyAndCharge || me.isStandAndCharge || me.isUseSkillAfterCharge || me.isCreateDark)
        {
            me.stopUseChargeSkill();
        }
        if (me.skillPaint != null || me.skillPaintRandomPaint != null || me.arr != null || me.dart != null)
        {
            me.skillPaint = null;
            me.skillPaintRandomPaint = null;
            me.indexSkill = 0;
            me.arr = null;
            me.dart = null;
        }
    }

    private void PrepareForPreCast(Char me, Char boss, List<Skill> orderedSkills, long now)
    {
        if (me == null || boss == null) return;

        // Stage 1 (Pre-cast): Halt animations, stand still in safe range, ensure KI, pre-select finisher skill
        ClearAnimationLockForKS(me);

        if (me.charFocus != boss)
        {
            me.FocusManualTo(boss);
        }
        me.cdir = (me.cx <= boss.cx) ? 1 : -1;

        Skill primarySkill = (orderedSkills != null && orderedSkills.Count > 0) ? orderedSkills[0] : null;
        if (primarySkill != null && primarySkill.template != null)
        {
            // Ensure enough KI (eat pean automatically if MP is below required mana)
            long totalManaNeed = 0;
            int checkCount = System.Math.Min(orderedSkills.Count, isKSBoss ? 3 : 1);
            for (int i = 0; i < checkCount; i++)
            {
                totalManaNeed += GetSkillManaNeed(me, orderedSkills[i]);
            }
            long safeManaTarget = (long)(totalManaNeed * 1.15);
            if (safeManaTarget < 1) safeManaTarget = 1;
            if (me.cMP < safeManaTarget && GameScr.hpPotion >= 1)
            {
                GameScr.gI().doUseHP();
            }

            // Position once inside safe attack range, then stand still so Execute needs zero MoveTo packets
            int safeDx = primarySkill.dx > 30 ? (primarySkill.dx - 15) : (primarySkill.dx > 0 ? primarySkill.dx : 45);
            int safeDy = primarySkill.dy > 30 ? (primarySkill.dy - 15) : (primarySkill.dy > 0 ? primarySkill.dy : 45);
            if (Res.abs(me.cx - boss.cx) > safeDx || Res.abs(me.cy - boss.cy) > safeDy)
            {
                if (now - lastKSBossPreCastMove >= 220L)
                {
                    int standOffset = System.Math.Min(35, System.Math.Max(15, safeDx / 2));
                    int targetX = (me.cx <= boss.cx) ? (boss.cx - standOffset) : (boss.cx + standOffset);
                    MoveTo(targetX, boss.cy);
                    me.currentMovePoint = null;
                    me.cvx = 0;
                    me.cvy = 0;
                    me.cdir = (me.cx <= boss.cx) ? 1 : -1;
                    lastKSBossPreCastMove = now;
                }
            }

            // Pre-select the primary finisher skill on the server during Pre-cast to save a packet during Execute
            int primaryId = primarySkill.template.id;
            if (lastServerSelectedSkillId != primaryId && ksPreSelectedSkillId != primaryId)
            {
                Service.gI().selectSkill(primaryId);
                ksPreSelectedSkillId = primaryId;
            }
            me.myskill = primarySkill;
        }
    }

    private void ComputeSmartLastHitMetrics(Char me, Char boss, Skill primarySkill, long now)
    {
        EnsureTrackingBoss(boss, now);

        // Prune old samples
        long cutoffSlow = now - 3500L;
        long cutoffFast = now - 700L;
        long cutoffUltra = now - 320L;
        long cutoffAttackers = now - 2200L;

        while (bossDamageSamples.Count > 0 && bossDamageSamples[0].timeMs < now - 4500L)
        {
            bossDamageSamples.RemoveAt(0);
        }

        long dmgSlow = 0;
        long firstSlowMs = now;
        long dmgFast = 0;
        long firstFastMs = now;
        long dmgUltra = 0;
        int recentDrops = 0;
        recentBossAttackers.Clear();

        for (int i = 0; i < bossDamageSamples.Count; i++)
        {
            BossDamageSample s = bossDamageSamples[i];
            if (s.attackerId >= 0 && s.timeMs >= cutoffAttackers)
            {
                recentBossAttackers.Add(s.attackerId);
            }
            if (s.damage <= 0) continue;

            if (s.timeMs >= cutoffSlow)
            {
                dmgSlow += s.damage;
                if (s.timeMs < firstSlowMs) firstSlowMs = s.timeMs;
            }
            if (s.timeMs >= cutoffFast)
            {
                dmgFast += s.damage;
                if (s.timeMs < firstFastMs) firstFastMs = s.timeMs;
                recentDrops++;
            }
            if (s.timeMs >= cutoffUltra)
            {
                dmgUltra += s.damage;
            }
        }

        double spanSlowSec = System.Math.Max((now - firstSlowMs) / 1000.0, 0.55);
        double spanFastSec = System.Math.Max((now - firstFastMs) / 1000.0, 0.28);

        double dpsSlow = (dmgSlow > 0) ? (dmgSlow / spanSlowSec) : 0.0;
        double dpsFast = (dmgFast > 0) ? (dmgFast / spanFastSec) : 0.0;
        double dpsUltra = (dmgUltra > 0) ? (dmgUltra / 0.32) : 0.0;

        // Decay DPS smoothly if no damage has landed recently
        long idleSinceDropMs = (trackedBossLastDropTimeMs > 0) ? (now - trackedBossLastDropTimeMs) : 9999L;
        if (idleSinceDropMs > 1200L)
        {
            double decay = System.Math.Max(0.0, 1.0 - (idleSinceDropMs - 1200L) / 1500.0);
            dpsSlow *= decay;
            dpsFast *= decay;
            dpsUltra *= decay;
        }

        int activeAttackers = recentBossAttackers.Count;
        if (activeAttackers == 0 && recentDrops > 0)
        {
            activeAttackers = 1;
        }

        double burstRatio = 1.0;
        if (dpsSlow > 1.0)
        {
            burstRatio = System.Math.Max(dpsFast, dpsUltra) / dpsSlow;
            if (burstRatio < 1.0) burstRatio = 1.0;
            if (burstRatio > 3.5) burstRatio = 3.5;
        }

        long maxHpRef = (trackedBossMaxHp > 0) ? trackedBossMaxHp : System.Math.Max(boss.cHPFull, boss.cHP);
        long baseHp = (trackedBossLastHp > 0) ? trackedBossLastHp : boss.cHP;
        double hpPct = (maxHpRef > 0) ? (baseHp * 100.0 / maxHpRef) : 100.0;

        // Trap A: Danger Zone (10%-15% HP, or custom hpKSBossPercent if set in [5..30])
        double dangerZonePct = (hpKSBossPercent >= 5 && hpKSBossPercent <= 30) ? hpKSBossPercent : 15.0;
        bool inDangerZone = (hpPct <= dangerZonePct);
        double dangerIntensity = 0.0;
        if (inDangerZone)
        {
            double rampSpan = System.Math.Max(5.0, dangerZonePct - 5.0);
            dangerIntensity = (dangerZonePct - hpPct) / rampSpan;
            if (dangerIntensity < 0.0) dangerIntensity = 0.0;
            if (dangerIntensity > 1.0) dangerIntensity = 1.0;
        }

        bool imminentUlt = HasImminentRivalBurst(boss, now, 500L);

        // Crowd Overkill & End-of-Fight Burst Spike Safety Multiplier
        double crowdFactor = System.Math.Min(0.65, System.Math.Max(0.0, (activeAttackers - 1) * 0.08));
        double dangerFactor = inDangerZone ? (0.15 + dangerIntensity * (0.20 + crowdFactor)) : 0.0;
        double ultFactor = imminentUlt ? 0.30 : 0.0;
        double safetyMultiplier = 1.0 + dangerFactor + ultFactor;
        if (safetyMultiplier > 2.25) safetyMultiplier = 2.25;

        // Blend fast/slow + apply proactive safety multiplier without double-counting an active burst
        double dpsObserved = System.Math.Max(dpsSlow * 0.35 + dpsFast * 0.65, dpsUltra * 0.85);
        double dpsEffective = System.Math.Max(dpsObserved, dpsSlow * safetyMultiplier);

        // Positive 2nd-order acceleration when crowd DPS is ramping up
        double dpsAccel = 0.0;
        if (dpsFast > dpsSlow && dpsEffective > 1.0)
        {
            dpsAccel = (dpsFast - dpsSlow) / 1.2;
            double maxAccel = dpsEffective * 2.0;
            if (dpsAccel > maxAccel) dpsAccel = maxAccel;
        }

        // Trap A Formula: T_cast_thuc = T_delay_skill + Ping / 2 + T_buffer
        double tDelaySkillMs = GetSkillCastDelayMs(primarySkill);
        double tBufferMs;
        if (ksBufferOverrideMs >= 0)
        {
            tBufferMs = ksBufferOverrideMs;
        }
        else if (inDangerZone)
        {
            // Dynamic 50ms - 150ms (+ jitter/ult cushion up to 180ms) in the 10%-15% danger zone
            double baseDangerBuf = 50.0 + dangerIntensity * 70.0;
            double crowdBuf = System.Math.Min(25.0, System.Math.Max(0.0, (activeAttackers - 2) * 4.0));
            double spikeBuf = System.Math.Min(25.0, System.Math.Max(0.0, (burstRatio - 1.2) * 20.0));
            double jitterBuf = System.Math.Min(25.0, estimatedPingJitterMs * 0.35);
            double ultBuf = imminentUlt ? 30.0 : 0.0;
            tBufferMs = baseDangerBuf + crowdBuf + spikeBuf + jitterBuf + ultBuf;
            if (tBufferMs < 50.0) tBufferMs = 50.0;
            if (tBufferMs > 180.0) tBufferMs = 180.0;
        }
        else
        {
            tBufferMs = 15.0 + System.Math.Min(25.0, estimatedPingJitterMs * 0.35) + (imminentUlt ? 45.0 : 0.0);
        }

        double tCastRealMs = tDelaySkillMs + (estimatedPingMs * 0.5) + tBufferMs;

        // Real-time HP Dead-Reckoning between server packets
        long deadReckonedHp = baseHp;
        if (dpsEffective > 1.0 && idleSinceDropMs < 900L && trackedBossLastHpTimeMs > 0)
        {
            double elapsedSec = (now - trackedBossLastHpTimeMs) / 1000.0;
            if (elapsedSec > 0.0)
            {
                if (elapsedSec > 0.45) elapsedSec = 0.45;
                double decayed = dpsEffective * elapsedSec + 0.5 * dpsAccel * elapsedSec * elapsedSec;
                deadReckonedHp = baseHp - (long)decayed;
                if (deadReckonedHp < 1L) deadReckonedHp = 1L;
            }
        }

        // Optimal Kill-Window targeting: aim for 45% of our guaranteed kill damage so jitter works symmetrically
        long myConservativeDmg = EstimateMyConservativeDamage(me, boss, primarySkill);
        long killWindowOffset = (long)(myConservativeDmg * 0.45);
        long hpToKillCenter = deadReckonedHp - killWindowOffset;
        if (hpToKillCenter < 0L) hpToKillCenter = 0L;

        double ttkZeroMs = ComputeKinematicTtkMs(deadReckonedHp, dpsEffective, dpsAccel);
        double ttkExecMs = ComputeKinematicTtkMs(hpToKillCenter, dpsEffective, dpsAccel);

        // Save snapshot for state transitions & HUD
        lastDpsSlow = dpsSlow;
        lastDpsFast = dpsFast;
        lastDpsEffective = dpsEffective;
        lastDpsAccel = dpsAccel;
        lastBurstRatio = burstRatio;
        lastSafetyMultiplier = safetyMultiplier;
        lastTtkZeroMs = ttkZeroMs;
        lastTtkExecMs = ttkExecMs;
        lastTDelaySkillMs = tDelaySkillMs;
        lastTBufferMs = tBufferMs;
        lastTCastRealMs = tCastRealMs;
        lastDeadReckonedHp = deadReckonedHp;
        lastEstimatedMyDmg = myConservativeDmg;
        lastActiveAttackersCount = activeAttackers;
        lastHasImminentRivalUlt = imminentUlt;
        lastInDangerZone = inDangerZone;
    }

    public void UpdateBossHP()
    {
        if (!isKSBoss && !isKSBossBangSkill1 && !focusBoss && !focusBossReverse) return;
        if (Char.isLoadingMap) return;

        long now = mSystem.currentTimeMillis();
        // Tighten HP/Ping polling to 100ms when approaching kill window or in danger zone
        long pollInterval = (ksBossPhase == KSBossPhase.PreCast || ksBossPhase == KSBossPhase.Execute || lastInDangerZone) ? 100L : 220L;
        if (now - lastRequestBossHP < pollInterval) return;
        lastRequestBossHP = now;

        // Clear stale unanswered ping request after 1500ms so measurement never stalls
        if (pendingInfoPingSentMs > 0 && now - pendingInfoPingSentMs > 1500L)
        {
            pendingInfoPingSentMs = 0;
        }

        MyVector vBoss = new();
        Char pinned = GetPinnedCharInZone();
        if (pinned != null && pinned.cHP > 0 && pinned.statusMe != 14)
        {
            vBoss.addElement(pinned);
        }
        for (int i = 0; i < GameScr.vCharInMap.size(); i++)
        {
            Char c = (Char)GameScr.vCharInMap.elementAt(i);
            if (IsValidBossForKS(c) && (pinned == null || c.charID != pinned.charID))
            {
                vBoss.addElement(c);
            }
        }
        if (vBoss.size() > 0)
        {
            Service.gI().requestPlayerInfo(vBoss);
        }
    }

    public void OnBossHPUpdated(Char updatedChar, long predictedHP = -1, long hitDamage = 0, int attackerId = -1, bool isCrit = false, bool isAuthoritative = true, bool isPollSync = false)
    {
        if ((!isKSBoss && !isKSBossBangSkill1) || updatedChar == null) return;
        if (!IsValidBossForKS(updatedChar) && (!hasPinnedChar || updatedChar.charID != pinnedCharId)) return;

        long effectiveHP = predictedHP >= 0 ? predictedHP : updatedChar.cHP;
        if (effectiveHP <= 0)
        {
            OnBossDied(updatedChar);
            return;
        }

        Char targetBoss = FindBossToKS();
        if (targetBoss == null || targetBoss.charID != updatedChar.charID)
        {
            return;
        }

        long now = mSystem.currentTimeMillis();
        if (isSmartKSBoss)
        {
            RecordBossHpSample(updatedChar, effectiveHP, hitDamage, attackerId, isCrit, isAuthoritative, isPollSync, now);
            if (isKSBoss)
            {
                EvaluateAndRunSmartKSBoss(true, GetSkillAtSlot(0), GetSkillAtSlot(1), GetSkillAtSlot(2));
            }
            else if (isKSBossBangSkill1)
            {
                EvaluateAndRunSmartKSBoss(true, GetSkillAtSlot(0));
            }
            return;
        }

        if (!IsBossHPReadyToKS(updatedChar, effectiveHP)) return;

        if (isKSBoss)
        {
            ExecuteKSBoss(true, effectiveHP, GetSkillAtSlot(0), GetSkillAtSlot(1), GetSkillAtSlot(2));
        }
        else if (isKSBossBangSkill1)
        {
            ExecuteKSBoss(true, effectiveHP, GetSkillAtSlot(0));
        }
    }

    private void EvaluateAndRunSmartKSBoss(bool forceImmediate, params Skill[] rawSkills)
    {
        if (isExecutingKSBoss || rawSkills == null || rawSkills.Length == 0) return;

        Char me = Char.myCharz();
        if (Char.isLoadingMap || me.stone || me.meDead || me.statusMe == 14 || me.statusMe == 5 || me.isFreez)
        {
            ksBossPhase = KSBossPhase.Idle;
            return;
        }

        Char boss = FindBossToKS();
        if (boss == null || boss.cHP <= 0 || boss.statusMe == 14)
        {
            if (trackedBossCharId != 0)
            {
                ResetKSBossTracker();
            }
            else
            {
                ksBossPhase = KSBossPhase.Idle;
            }
            return;
        }

        long now = mSystem.currentTimeMillis();
        List<Skill> orderedSkills = GetOrderedKSBossSkills(rawSkills);
        if (orderedSkills.Count == 0)
        {
            ksBossPhase = KSBossPhase.Idle;
            return;
        }

        // Pick first ready skill as timing reference (or primary finisher if all on cooldown)
        Skill refSkill = orderedSkills[0];
        for (int i = 0; i < orderedSkills.Count; i++)
        {
            if (IsSkillCooldownReady(orderedSkills[i], now))
            {
                refSkill = orderedSkills[i];
                break;
            }
        }

        ComputeSmartLastHitMetrics(me, boss, refSkill, now);

        // Trap B Stage 1 (Pre-cast) window: TTK <= T_cast * 2.5 (or 0.75s - 1.0s before fire)
        double tPreCastWindowMs = System.Math.Max(lastTCastRealMs * 2.5, 750.0);
        if (tPreCastWindowMs > 2200.0) tPreCastWindowMs = 2200.0;

        bool hasActiveDps = (lastDpsEffective > 1.0 && trackedBossLastDropTimeMs > 0 && (now - trackedBossLastDropTimeMs) <= 1500L);
        bool manualFloorHit = (hpKSBoss > 0 && lastDeadReckonedHp <= hpKSBoss);
        bool manualFloorPreCast = (hpKSBoss > 0 && lastDeadReckonedHp <= (long)(hpKSBoss * 2.5));
        bool guaranteedOneShot = (lastEstimatedMyDmg > 0 && lastDeadReckonedHp <= lastEstimatedMyDmg);
        bool nearOneShotPreCast = (lastEstimatedMyDmg > 0 && lastDeadReckonedHp <= lastEstimatedMyDmg * 3L);

        // Stage 2 (Execute): TTK <= T_cast_thuc (or Kill-Window / 1-shot / manual floor reached)
        bool shouldExecute =
            manualFloorHit ||
            guaranteedOneShot ||
            (hasActiveDps && (lastTtkExecMs <= lastTCastRealMs || lastTtkZeroMs <= lastTCastRealMs));

        if (shouldExecute)
        {
            ksBossPhase = KSBossPhase.Execute;
            ksPreCastHoldUntilMs = now + 600L;
            ExecuteSmartFinisher(me, boss, orderedSkills, forceImmediate, now);
            return;
        }

        // Stage 1 (Pre-cast): Halt auto-attack, clear animation lock, ensure KI, stand still & pre-select skill
        bool shouldPreCast =
            manualFloorPreCast ||
            nearOneShotPreCast ||
            (hasActiveDps && (lastTtkZeroMs <= tPreCastWindowMs || lastTtkExecMs <= tPreCastWindowMs)) ||
            (lastHasImminentRivalUlt && lastInDangerZone && hasActiveDps && lastTtkZeroMs <= tPreCastWindowMs * 1.6) ||
            (now < ksPreCastHoldUntilMs);

        if (shouldPreCast)
        {
            if (ksBossPhase != KSBossPhase.PreCast)
            {
                ksPreSelectedSkillId = -1;
            }
            ksBossPhase = KSBossPhase.PreCast;
            if (hasActiveDps && (lastTtkZeroMs <= tPreCastWindowMs || lastTtkExecMs <= tPreCastWindowMs))
            {
                ksPreCastHoldUntilMs = now + 600L; // Anti-flicker hysteresis
            }
            PrepareForPreCast(me, boss, orderedSkills, now);
            return;
        }

        ksBossPhase = KSBossPhase.Tracking;
        ksPreSelectedSkillId = -1;
    }

    private void ExecuteSmartFinisher(Char me, Char boss, List<Skill> orderedSkills, bool forceImmediate, long now)
    {
        if (isExecutingKSBoss || orderedSkills == null || orderedSkills.Count == 0) return;
        if (!forceImmediate && now - lastKSBoss < 12L) return;

        // Crowd Anti-Miss Volley logic in 3-skill mode:
        // - If 1 hit can kill AND crowd >= 3 AND boss still has >35ms left -> micro-stagger 1 skill per ~45ms to cover timing jitter!
        // - Otherwise -> fire all ready attack skills together to maximize combined burst Kill Window!
        bool useMicroStagger =
            isKSBoss &&
            orderedSkills.Count > 1 &&
            lastActiveAttackersCount >= 3 &&
            lastEstimatedMyDmg > 0 &&
            lastDeadReckonedHp <= (long)(lastEstimatedMyDmg * 1.15) &&
            lastTtkZeroMs > 35.0;

        if (useMicroStagger)
        {
            long staggerMs = (long)System.Math.Min(65.0, System.Math.Max(35.0, estimatedPingJitterMs + 25.0));
            if (lastKSBossStagger > 0 && (now - lastKSBossStagger) < staggerMs)
            {
                return;
            }
        }

        isExecutingKSBoss = true;
        try
        {
            ClearAnimationLockForKS(me);
            if (me.charFocus != boss)
            {
                me.FocusManualTo(boss);
            }
            me.cdir = (me.cx <= boss.cx) ? 1 : -1;

            bool usedAny = false;
            int maxDispatch = useMicroStagger ? 1 : orderedSkills.Count;
            int dispatched = 0;

            for (int i = 0; i < orderedSkills.Count && dispatched < maxDispatch; i++)
            {
                Skill skill = orderedSkills[i];
                if (!IsSkillCooldownReady(skill, now)) continue;

                long manaNeed = GetSkillManaNeed(me, skill);
                if (me.cMP < manaNeed)
                {
                    if (GameScr.hpPotion >= 1)
                    {
                        GameScr.gI().doUseHP();
                    }
                    if (me.cMP < manaNeed) continue;
                }

                if (DispatchSingleKSSkill(me, boss, skill))
                {
                    SetUsedSkill(skill);
                    usedAny = true;
                    dispatched++;
                }
            }

            if (usedAny)
            {
                lastKSBoss = now;
                lastKSBossStagger = now;
            }
        }
        finally
        {
            isExecutingKSBoss = false;
        }
    }

    private bool DispatchSingleKSSkill(Char @char, Char boss, Skill skill)
    {
        if (@char == null || boss == null || skill == null || skill.template == null) return false;

        int maxDx = skill.dx > 0 ? skill.dx : 50;
        int maxDy = skill.dy > 0 ? skill.dy : 50;
        if (Res.abs(@char.cx - boss.cx) > maxDx || Res.abs(@char.cy - boss.cy) > maxDy)
        {
            MoveTo(boss.cx, boss.cy);
        }

        @char.cdir = (@char.cx <= boss.cx) ? 1 : -1;

        int id = skill.template.id;
        if (lastServerSelectedSkillId != id)
        {
            Service.gI().selectSkill(id);
        }
        @char.myskill = skill;

        if (id == 6)
        {
            Service.gI().skill_not_focus(0);
        }
        else if (id == 8)
        {
            Service.gI().skill_not_focus(1);
        }
        else if (id == 12)
        {
            Service.gI().skill_not_focus(8);
        }
        else if (id == 13)
        {
            Service.gI().skill_not_focus(6);
        }
        else if (id == 14)
        {
            Service.gI().skill_not_focus(7);
        }
        else if (id == 19)
        {
            Service.gI().skill_not_focus(9);
        }
        else if (id == 21)
        {
            Service.gI().skill_not_focus(10);
        }
        else if (id == 10 || id == 11)
        {
            Service.gI().skill_not_focus(4);
            MyVector vCharCharge = new();
            vCharCharge.addElement(boss);
            Service.gI().sendPlayerAttack(new MyVector(), vCharCharge, 2);
        }
        else if (skill.template.type == 3 || skill.template.type == 2)
        {
            GameScr.gI().doUseSkill(skill, true);
        }
        else
        {
            MyVector vChar = new();
            vChar.addElement(boss);
            Service.gI().sendPlayerAttack(new MyVector(), vChar, 2);
        }

        return true;
    }

    private void ExecuteKSBoss(bool forceImmediate, long overrideHP, params Skill[] skills)
    {
        if (isExecutingKSBoss || skills == null || skills.Length == 0) return;

        Char @char = Char.myCharz();
        if (Char.isLoadingMap || @char.stone || @char.meDead || @char.statusMe == 14 || @char.statusMe == 5 || @char.isFreez)
        {
            return;
        }

        Char boss = FindBossToKS();
        if (boss == null) return;

        if (@char.charFocus != boss)
        {
            @char.FocusManualTo(boss);
        }

        if (!IsBossHPReadyToKS(boss, overrideHP)) return;

        long now = mSystem.currentTimeMillis();
        if (!forceImmediate && now - lastKSBoss < 15L) return;

        isExecutingKSBoss = true;
        try
        {
            bool usedAny = false;
            for (int i = 0; i < skills.Length; i++)
            {
                Skill skill = skills[i];
                if (!IsSkillCooldownReady(skill, now)) continue;

                long manaNeed = GetSkillManaNeed(@char, skill);
                if (@char.cMP < manaNeed) continue;

                if (DispatchSingleKSSkill(@char, boss, skill))
                {
                    SetUsedSkill(skill);
                    usedAny = true;
                }
            }

            if (usedAny)
            {
                lastKSBoss = now;
            }
        }
        finally
        {
            isExecutingKSBoss = false;
        }
    }

    public void KSBossBangSkill1()
    {
        if (!isKSBossBangSkill1)
        {
            if (!isKSBoss && ksBossPhase != KSBossPhase.Idle)
            {
                ResetKSBossTracker();
            }
            return;
        }
        if (isSmartKSBoss)
        {
            EvaluateAndRunSmartKSBoss(false, GetSkillAtSlot(0));
            return;
        }
        ExecuteKSBoss(false, -1, GetSkillAtSlot(0));
    }

    public void KSBoss()
    {
        if (!isKSBoss)
        {
            if (!isKSBossBangSkill1 && ksBossPhase != KSBossPhase.Idle)
            {
                ResetKSBossTracker();
            }
            return;
        }
        if (isSmartKSBoss)
        {
            EvaluateAndRunSmartKSBoss(false, GetSkillAtSlot(0), GetSkillAtSlot(1), GetSkillAtSlot(2));
            return;
        }
        ExecuteKSBoss(false, -1, GetSkillAtSlot(0), GetSkillAtSlot(1), GetSkillAtSlot(2));
    }

    #endregion

    public int GetMapID(string mapName)
    {
        if (string.IsNullOrEmpty(mapName) || XmapController.mapNames == null)
        {
            return -1;
        }

        string cleanMap = mapName.Trim();
        for (int i = 0; i < XmapController.mapNames.Length; i++)
        {
            if (XmapController.mapNames[i] != null &&
                string.Equals(XmapController.mapNames[i].Trim(), cleanMap, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }
        for (int i = 0; i < XmapController.mapNames.Length; i++)
        {
            if (XmapController.mapNames[i] != null &&
                (XmapController.mapNames[i].Trim().IndexOf(cleanMap, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 cleanMap.IndexOf(XmapController.mapNames[i].Trim(), StringComparison.OrdinalIgnoreCase) >= 0))
            {
                return i;
            }
        }
        return -1;
    }

    private string CharGender(Char @char)
    {
        string result;
        if (@char.cTypePk == 5)
        {
            result = "BOSS";
        }
        else if (@char.cgender == 0)
        {
            result = "TĐ";
        }
        else if (@char.cgender == 1)
        {
            result = "NM";
        }
        else if (@char.cgender == 2)
        {
            result = "XD";
        }
        else
        {
            result = "";
        }
        return result;
    }

    public void UseItem(int itemId)
    {
        int index = FindItemIndex(itemId);
        if (index != -1)
        {
            Service.gI().useItem(0, 1, (sbyte)index, -1);
            return;
        }
        GameScr.info1.addInfo("Không tìm thấy vật phẩm", 0);
    }

    public void UseItemAuto()
    {
        if (!startAutoItem)
        {
            System.Threading.Tasks.Task.Delay(10000).ContinueWith(t => startAutoItem = true);
            return;
        }
        if (listItemAuto.Count > 0 && startAutoItem)
        {
            for (int i = 0; i < Char.myCharz().arrItemBag.Length; i++)
            {
                Item item = Char.myCharz().arrItemBag[i];
                foreach (ItemAuto itemAuto in listItemAuto)
                {
                    if (item != null && item.template.iconID == itemAuto.iconID && item.template.id == itemAuto.id && !ItemTime.isExistItem(item.template.iconID))
                    {
                        Service.gI().useItem(0, 1, (sbyte)FindItemIndex(item.template.id), -1);
                        break;
                    }
                }
            }
        }
    }

    private void AutoHoiSinh()
    {
        if (Char.myCharz().cHP <= 0 || Char.myCharz().meDead || Char.myCharz().statusMe == 14)
        {
            Service.gI().wakeUpFromDead();
        }
    }

    //public static void AutoLogin()
    //{
    //    Thread.Sleep(1000);
    //    while (ServerListScreen.testConnect != 2)
    //    {
    //        GameCanvas.serverScreen.switchToMe();
    //        Thread.Sleep(1000);
    //    }
    //    GameCanvas.loginScr ??= new LoginScr();
    //    GameCanvas.loginScr.switchToMe();
    //    Thread.Sleep(500);

    //    Account account = FindAccWithUsername(accAutoLogin);
    //    if (account.getUsername().Length > 0)
    //    {
    //        Rms.saveRMSString("acc", account.getUsername());
    //        Rms.saveRMSString("pass", account.getPassword());
    //        if (GameCanvas.currentScreen == GameCanvas.loginScr)
    //        {
    //            GameCanvas.loginScr.setUserPass();
    //        }
    //    }

    //    Thread.Sleep(500);
    //    GameCanvas.loginScr.doLogin();
    //}

    public static int GetCurrPhaLe(Item item)
    {
        for (int i = 0; i < item.itemOption.Length; i++)
        {
            if (item.itemOption[i].optionTemplate.id == 107)
            {
                return item.itemOption[i].param;
            }
        }
        return 0;
    }

    public void AutoPhaLe()
    {
        while (isAutoPhaLe)
        {
            if (TileMap.mapID != 5)
            {
                GameScr.info1.addInfo("Cần đến Đảo Kame để sử dụng Tự động Pha lê hóa", 0);
                Thread.Sleep(500);
                break;
            }
            if (currPhale >= maxPhale && itemPhale != null && currPhale >= 0 && maxPhale > 0)
            {
                Sound.start(1f, Sound.l1);
                GameScr.info1.addInfo("Đã đạt đến số sao yêu cầu", 0);
                maxPhale = -1;
                itemPhale = null;
            }
            if (Char.myCharz().xu > 10000000000L)
            {
                GotoNpc(21);
                if (itemPhale != null && maxPhale > 0)
                {
                    while (!GameCanvas.menu.showMenu)
                    {
                        Service.gI().combine(1, GameCanvas.panel.vItemCombine);
                        Thread.Sleep(100);
                    }
                    Service.gI().confirmMenu(21, 0);
                    GameCanvas.menu.doCloseMenu();
                    GameCanvas.panel.currItem = null;
                    GameCanvas.panel.chatTField.isShow = false;
                }
            }
            else if (itemPhale != null)
            {
                BanVang();
            }
            Thread.Sleep(500);
        }
    }

    private void BanVang()
    {
        if (TileMap.mapID != 5)
        {
            GameScr.info1.addInfo("Cần đến Đảo Kame để Tự động bán vàng", 0);
            Thread.Sleep(1000);
            return;
        }
        if (Input.GetKey(KeyCode.Q))
        {
            GameScr.info1.addInfo("Dừng bán vàng", 0);
            return;
        }
        while (Char.myCharz().xu <= 60000000000L && !Input.GetKey(KeyCode.Q))
        {
            if (FindItemIndex(457) == -1)
            {
                GameScr.info1.addInfo("Không tìm thấy thỏi vàng", 0);
                if (isAutoPhaLe)
                {
                    isAutoPhaLe = false;
                    GameScr.info1.addInfo("Vàng không đủ, đã tắt Tự động Pha lê hóa", 0);
                }
                return;
            }
            Service.gI().useItem(0, 1, (sbyte)FindItemIndex(457), -1);
            GameScr.info1.addInfo("Đang bán thỏi vàng", 0);
            Thread.Sleep(500);
        }
        GameScr.info1.addInfo("Đã bán xong", 0);
        Thread.Sleep(500);
    }

    public static Item FindItemBagWithIndexUI(int index)
    {
        foreach (Item item in Char.myCharz().arrItemBag)
        {
            if (item != null && item.indexUI == index)
            {
                return item;
            }
        }
        return null;
    }

    public void CollectAllThuongDe()
    {
        isCollectAll = true;
        Service.gI().openMenu(19);
        Service.gI().confirmMenu(19, 2);
        Service.gI().confirmMenu(19, 1);
        Service.gI().buyItem(2, 0, 0);
        Thread.Sleep(2000);
        isCollectAll = false;
    }

    private void OpenMenuThuongDe()
    {
        isOpenThuongDe = true;
        Service.gI().openMenu(19);
        Service.gI().confirmMenu(19, 2);
        Service.gI().confirmMenu(19, 0);
        isOpenThuongDe = false;
    }

    public void quayThuongDe()
    {
        if (!isCollectAll && !isOpenThuongDe)
        {
            if (!isPaintThuongDe && TileMap.mapID == 45)
            {
                OpenMenuThuongDe();
                return;
            }
            if (TileMap.mapID == 45)
            {
                if (Input.GetKey("q") || Char.myCharz().xu <= 200000000L)
                {
                    GameScr.info1.addInfo("Đã tắt Auto VQMM (2)", 0);
                    isAutoVQMM = false;
                    return;
                }
                Service.gI().openMenu(19);
                Service.gI().SendCrackBall(2, 7);
            }
        }
    }

    public bool Chat(string text)
    {
        if (text == "ghim")
        {
            TogglePinChar();
            return true;
        }
        if (text.StartsWith("ghim "))
        {
            SetPinnedCharById(text.Substring(5));
            return true;
        }
        if (text == "ask" || text == "autoskill")
        {
            isAutoSkill = !isAutoSkill;
            GameScr.info1.addInfo("Auto Skill: " + (isAutoSkill ? "Bật" : "Tắt"), 0);
            return true;
        }
        if (text == "abm" || text == "bomong")
        {
            ToggleAutoBoMong();
            return true;
        }
        if (text == "abm hn" || text == "bomong hn")
        {
            autoBoMongTaskType = 0;
            GameScr.info1.addInfo("Auto Bò Mộng: Nhiệm vụ Hàng ngày", 0);
            return true;
        }
        if (text == "abm tl" || text == "bomong tl")
        {
            autoBoMongTaskType = 1;
            GameScr.info1.addInfo("Auto Bò Mộng: Nhiệm vụ Tu luyện (Level " + autoBoMongLevel + ")", 0);
            return true;
        }
        if (text.StartsWith("abm lv ") || text.StartsWith("bomong lv "))
        {
            string lvStr = text.Replace("abm lv ", "").Replace("bomong lv ", "").Trim();
            if (int.TryParse(lvStr, out int lv) && lv >= 1 && lv <= 5)
            {
                autoBoMongTaskType = 1;
                autoBoMongLevel = lv;
                GameScr.info1.addInfo("Auto Bò Mộng: Tu luyện Level " + autoBoMongLevel, 0);
                return true;
            }
        }
        if (text == "debug")
        {
            isDebugEnable = !isDebugEnable;
            GameScr.info1.addInfo("Debugging Mode: " + (isDebugEnable ? "ON" : "OFF"), 0);
            return true;
        }
        if (text == "loadskill")
        {
            perform(57, null);
            return true;
        }
        if (text == "ak")
        {
            perform(42, null);
            return true;
        }
        if (text == "ts")
        {
            perform(44, null);
            return true;
        }
        if (text == "tsnguoi")
        {
            perform(48, null);
            return true;
        }
        if (text == "vqmm")
        {
            isPaintThuongDe = false;
            isAutoVQMM = !isAutoVQMM;
            GameScr.info1.addInfo("Auto VQMM: " + (isAutoVQMM ? "Bật" : "Tắt"), 0);
            return true;
        }
        if (text == "ukhu")
        {
            isUpdateZones = !isUpdateZones;
            GameScr.info1.addInfo("Tự động cập nhật khu: " + (isUpdateZones ? "Bật" : "Tắt"), 0);
            return true;
        }
        // Start With
        if (text.StartsWith("k "))
        {
            bool success = int.TryParse(text.Replace("k ", ""), out int khu);
            if (success && khu >= 0)
            {
                Service.gI().requestChangeZone(khu, -1);
            }
            return true;
        }
        if (text.StartsWith("s "))
        {
            ChangeGameSpeed(text.Replace("s ", ""));
            return true;
        }
        if (text.StartsWith("atc "))
        {
            textAutoChat = text.Replace("atc ", "");
            return true;
        }
        if (text.StartsWith("atctg "))
        {
            textAutoChatTG = text.Replace("atctg ", "");
            return true;
        }

        //if (text == "attnl")
        //{
        //    Mod.isAutoTTNL = !Mod.isAutoTTNL;
        //    GameScr.info1.addInfo("Auto TTNL: " + (Mod.isAutoTTNL ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text == "abfdt")
        //{
        //    Mod.aDauDeTu = !Mod.aDauDeTu;
        //    GameScr.info1.addInfo("Auto buff đậu theo chỉ số đệ tử: " + (Mod.aDauDeTu ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text.StartsWith("bhpdt "))
        //{
        //    Mod.csHPDeTu = int.Parse(text.Split(new char[]
        //    {
        //        ' '
        //    })[1]);
        //    GameScr.info1.addInfo("HP buff đậu đệ tử: " + NinjaUtil.getMoneys((long)Mod.csHPDeTu), 0);
        //    text = "";
        //}
        //if (text.StartsWith("bkidt "))
        //{
        //    Mod.csKIDeTu = int.Parse(text.Split(new char[]
        //    {
        //        ' '
        //    })[1]);
        //    GameScr.info1.addInfo("KI buff đậu đệ tử: " + NinjaUtil.getMoneys((long)Mod.csKIDeTu), 0);
        //    text = "";
        //}
        //if (text == "abf")
        //{
        //    Mod.aBuffDau = !Mod.aBuffDau;
        //    GameScr.info1.addInfo("Auto buff đậu theo chỉ số: " + (Mod.aBuffDau ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text.StartsWith("bhp "))
        //{
        //    Mod.csHP = int.Parse(text.Split(new char[]
        //    {
        //        ' '
        //    })[1]);
        //    GameScr.info1.addInfo("HP buff đậu: " + NinjaUtil.getMoneys((long)Mod.csHP), 0);
        //    text = "";
        //}
        //if (text.StartsWith("bki "))
        //{
        //    Mod.csKI = int.Parse(text.Split(new char[]
        //    {
        //        ' '
        //    })[1]);
        //    GameScr.info1.addInfo("KI buff đậu: " + NinjaUtil.getMoneys((long)Mod.csKI), 0);
        //    text = "";
        //}
        //if (text == "akhu")
        //{
        //    Mod.isAutoVeKhu = !Mod.isAutoVeKhu;
        //    GameScr.info1.addInfo((Mod.isAutoVeKhu ? "Auto về khu cũ khi Login: Bật" : "Auto về khu cũ khi Login: Tắt") ?? "", 0);
        //    text = "";
        //}
        //if (text == "kk")
        //{
        //    Mod.khoakhu = !Mod.khoakhu;
        //    GameScr.info1.addInfo("Khóa chuyển khu: " + (Mod.khoakhu ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text == "kmap")
        //{
        //    Mod.khoamap = !Mod.khoamap;
        //    GameScr.info1.addInfo("Khóa map: " + (Mod.khoamap ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text == "nmt")
        //{
        //    if (Mod.getX(0) > 0 && Mod.getY(0) > 0)
        //    {
        //        Mod.GotoXY(Mod.getX(0), Mod.getY(0));
        //    }
        //    else
        //    {
        //        Mod.GotoXY(30, PickMobController.GetYsd(30));
        //    }
        //    text = "";
        //}
        //if (text == "nmp")
        //{
        //    if (Mod.getX(2) > 0 && Mod.getY(2) > 0)
        //    {
        //        Mod.GotoXY(Mod.getX(2), Mod.getY(2));
        //    }
        //    else
        //    {
        //        Mod.GotoXY(TileMap.pxw - 30, PickMobController.GetYsd(TileMap.pxw - 30));
        //    }
        //    text = "";
        //}
        //if (text == "nmg")
        //{
        //    if (Mod.getX(1) > 0 && Mod.getY(1) > 0)
        //    {
        //        Mod.GotoXY(Mod.getX(1), Mod.getY(1));
        //        Service.gI().getMapOffline();
        //        Service.gI().requestChangeMap();
        //    }
        //    else
        //    {
        //        Mod.GotoXY(TileMap.pxw / 2, PickMobController.GetYsd(TileMap.pxw / 2));
        //    }
        //    text = "";
        //}
        //if (text == "nmtr")
        //{
        //    if (Mod.getX(3) > 0 && Mod.getY(3) > 0)
        //    {
        //        Mod.GotoXY(Mod.getX(3), Mod.getY(3));
        //    }
        //    text = "";
        //}
        //if (text.StartsWith("do "))
        //{
        //    Mod.bossCanDo = text.Replace("do ", "");
        //    GameScr.info1.addInfo("Boss cần dò: " + Mod.bossCanDo, 0);
        //    text = "";
        //}
        //if (text.StartsWith("dk "))
        //{
        //    Mod.zoneMacDinh = int.Parse(text.Replace("dk ", ""));
        //    GameScr.info1.addInfo("Dò boss từ khu " + Mod.zoneMacDinh, 0);
        //    text = "";
        //}
        //if (text == "clrz")
        //{
        //    Mod.zoneMacDinh = 0;
        //    GameScr.info1.addInfo("Reset khu dò boss xuống", 0);
        //    text = "";
        //}
        //if (text == "doall")
        //{
        //    Mod.doBoss = !Mod.doBoss;
        //    GameScr.info1.addInfo("Dò boss: " + (Mod.doBoss ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        if (text == "telex" || text == "gotiengviet")
        {
            perform(61, null);
            return true;
        }
        if (text == "fboss")
        {
            perform(52, null);
            return true;
        }
        if (text == "fbossn" || text == "fboss2")
        {
            perform(355, null);
            return true;
        }
        if (text == "ksbs1")
        {
            isKSBoss = false;
            isKSBossBangSkill1 = !isKSBossBangSkill1;
            if (!isKSBossBangSkill1) ResetKSBossTracker();
            string modeStr = isSmartKSBoss ? "Smart TTK" : GetKSBossThresholdText();
            GameScr.info1.addInfo("KS Boss Skill 1: " + (isKSBossBangSkill1 ? "Bật (" + modeStr + ")" : "Tắt"), 0);
            return true;
        }
        if (text == "ksb")
        {
            isKSBossBangSkill1 = false;
            isKSBoss = !isKSBoss;
            if (!isKSBoss) ResetKSBossTracker();
            string modeStr = isSmartKSBoss ? "Smart TTK" : GetKSBossThresholdText();
            GameScr.info1.addInfo("KS Boss 3 chiêu: " + (isKSBoss ? "Bật (" + modeStr + ")" : "Tắt"), 0);
            return true;
        }
        if (text == "kssmart")
        {
            isSmartKSBoss = !isSmartKSBoss;
            if (!isSmartKSBoss) ResetKSBossTracker();
            GameScr.info1.addInfo("Smart Last-Hit (TTK + Pre-cast): " + (isSmartKSBoss ? "Bật" : "Tắt (Spam thường)"), 0);
            return true;
        }
        if (text == "kshud")
        {
            showKSBossHud = !showKSBossHud;
            GameScr.info1.addInfo("HUD KS Boss: " + (showKSBossHud ? "Bật" : "Tắt"), 0);
            return true;
        }
        if (text.StartsWith("ksbuf "))
        {
            SetKSBuffer(text.Substring(6));
            return true;
        }
        if (text.StartsWith("ksdelay "))
        {
            SetKSExtraDelay(text.Substring(8));
            return true;
        }
        if (text.StartsWith("hpboss "))
        {
            SetHPKSBoss(text.Substring(7));
            return true;
        }
        //if (text == "ttsp")
        //{
        //    Mod.isThongTinSuPhu = !Mod.isThongTinSuPhu;
        //    GameScr.info1.addInfo("Thông Tin Sư Phụ: " + (Mod.isThongTinSuPhu ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text == "ttdt")
        //{
        //    Mod.isThongTinDeTu = !Mod.isThongTinDeTu;
        //    GameScr.info1.addInfo("Thông Tin Đệ Tử: " + (Mod.isThongTinDeTu ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text == "xtb")
        //{
        //    Mod.xoaTauBay = !Mod.xoaTauBay;
        //    GameScr.info1.addInfo("Xóa tàu bay: " + (Mod.xoaTauBay ? "Tắt" : "Bật"), 0);
        //    text = "";
        //}
        //if (text == "xht")
        //{
        //    Mod.xoaHieuUngHopThe = !Mod.xoaHieuUngHopThe;
        //    GameScr.info1.addInfo("Hiệu ứng hợp thể: " + (Mod.xoaHieuUngHopThe ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text == "kvt")
        //{
        //    Mod.ghimX = Char.myCharz().cx;
        //    Mod.ghimY = Char.myCharz().cy;
        //    Mod.isKhoaViTri = !Mod.isKhoaViTri;
        //    GameScr.info1.addInfo("Khóa vị trí: " + (Mod.isKhoaViTri ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text == "ttnv")
        //{
        //    Mod.isBossM = false;
        //    Mod.isPKM = false;
        //    Mod.trangThai = !Mod.trangThai;
        //    GameScr.info1.addInfo("Trạng thái nhân vật đang trỏ: " + (Mod.trangThai ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}

        //if (text == "pkm")
        //{
        //    Mod.isPKM = !Mod.isPKM;
        //    Mod.isBossM = false;
        //    Mod.trangThai = false;
        //    GameScr.info1.addInfo("Bọn đấm nhau được trong khu: " + (Mod.isPKM ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text == "gdl")
        //{
        //    Mod.giamDungLuong = !Mod.giamDungLuong;
        //    GameScr.info1.addInfo("Giảm dung lượng: " + (Mod.giamDungLuong ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text == "xoamap")
        //{
        //    Mod.xoamap = !Mod.xoamap;
        //    GameScr.info1.addInfo("Xóa map: " + (Mod.xoamap ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text == "gmt")
        //{
        //    Mod.isGMT = false;
        //    text = "";
        //}
        //if (text.StartsWith("gmt "))
        //{
        //    int num = int.Parse(text.Remove(0, 4));
        //    if (num < GameScr.vCharInMap.size())
        //    {
        //        Mod.isGMT = true;
        //        Mod.charMT = (Char)GameScr.vCharInMap.elementAt(num);
        //    }
        //    text = "";
        //}
        //if (text == "abt")
        //{
        //    Mod.isAutoBT = !Mod.isAutoBT;
        //    GameScr.info1.addInfo("Auto bông tai: " + (Mod.isAutoBT ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text.StartsWith("bt "))
        //{
        //    Mod.timeBT = int.Parse(text.Replace("bt ", ""));
        //    GameScr.info1.addInfo("Delay auto bông tai: " + Mod.timeBT + "s", 0);
        //    text = "";
        //}
        //if (text == "anz")
        //{
        //    Mod.isAutoNhatXa = !Mod.isAutoNhatXa;
        //    if (Mod.isAutoNhatXa)
        //    {
        //        Mod.xNhatXa = Char.myCharz().cx;
        //        Mod.yNhatXa = Char.myCharz().cy;
        //        GameScr.info1.addInfo(string.Concat(new object[]
        //        {
        //            "Tọa Độ : ",
        //            Char.myCharz().cx,
        //            "|",
        //            Char.myCharz().cy
        //        }), 0);
        //    }
        //    GameScr.info1.addInfo("Auto Nhặt Xa : " + (Mod.isAutoNhatXa ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text.StartsWith("ndc "))
        //{
        //    Mod.textAutoChat = text.Replace("ndc ", "");
        //    GameScr.info1.addInfo("Nội dung auto chat : " + Mod.textAutoChat, 0);
        //    text = "";
        //}
        //if (text.StartsWith("ndctg "))
        //{
        //    Mod.textAutoChatTG = text.Replace("ndc ", "");
        //    GameScr.info1.addInfo("Nội dung auto chat thế giới : " + Mod.textAutoChatTG, 0);
        //    text = "";
        //}
        //if (text == "atchattg")
        //{
        //    Mod.isAutoCTG = !Mod.isAutoCTG;
        //    GameScr.info1.addInfo("Auto Chat Thế Giới: " + (Mod.isAutoCTG ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text == "atc")
        //{
        //    Mod.achat = !Mod.achat;
        //    GameScr.info1.addInfo("Auto chat : " + (Mod.achat ? "Bật" : "Tắt"), 0);
        //    text = string.Empty;
        //}
        //if (text.StartsWith("go "))
        //{
        //    int num2 = int.Parse(text.Remove(0, 3));
        //    if (num2 < GameScr.vCharInMap.size())
        //    {
        //        Char @char = (Char)GameScr.vCharInMap.elementAt(num2);
        //        Mod.GotoXY(@char.cx, @char.cy);
        //        Char.myCharz().focusManualTo(@char);
        //    }
        //    text = "";
        //}
        //if (text == "showhp")
        //{
        //    Mod.nvat = !Mod.nvat;
        //    GameScr.info1.addInfo("Thông tin người chơi trong map: " + (Mod.nvat ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        //if (text.StartsWith("kx "))
        //{
        //    new Thread(new ParameterizedThreadStart(Mod.VaoKhu)).Start(int.Parse(text.Remove(0, 3)));
        //    text = "";
        //}
        //if (text.StartsWith("tdc "))
        //{
        //    Mod.tocdochay = int.Parse(text.Replace("tdc ", ""));
        //    GameScr.info1.addInfo("Tốc độ phóng: " + Mod.tocdochay, 0);
        //    text = "";
        //}
        //if (text == "dapdo")
        //{
        //    Mod.isDapDo = !Mod.isDapDo;
        //    new Thread(new ThreadStart(Mod.AutoDapDo)).Start();
        //    GameScr.info1.addInfo("Đập đồ: " + (Mod.isDapDo ? "Bật" : "Tắt"), 0);
        //    text = "";
        //}
        return false;
    }

    private void UpdateTouch()
    {
        if (GameScr.gI().isNotPaintTouchControl())
        {
            return;
        }

        if (GameCanvas.isPointerHoldIn(modKeyPosX + 2, modKeyPosY - 41, 32, 32))
        {
            if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
            {
                UseItem(194);
                GameCanvas.clearAllPointerEvent();
            }
        }
        // F button
        else if (GameCanvas.isPointerHoldIn(modKeyPosX - 39, modKeyPosY + 6, 32, 32))
        {
            if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
            {
                UsePorata();
                GameCanvas.clearAllPointerEvent();
            }
        }
        // M button
        else if (GameCanvas.isPointerHoldIn(modKeyPosX - 84, modKeyPosY + 47, 32, 32))
        {
            if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
            {
                userOpenZones = true;
                Service.gI().openUIZone();
                GameCanvas.clearAllPointerEvent();
            }
        }
        // Open Menu Mod
        else if (GameCanvas.isPointerHoldIn(GameScr.imgPanel.getWidth() + 8, 3, GameScr.imgModFunc.getWidth() + 2, GameScr.imgModFunc.getHeight() + 2))
        {
            if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
            {
                OpenMenu();
                SoundMn.gI().buttonClick();
                GameCanvas.clearAllPointerEvent();
            }
        }
    }
    private long currTimeLogin;
    //public IEnumerator AutoLogin2()
    //{
    //    yield return new WaitForSecondsRealtime(10f);
    //    if (GameCanvas.currentScreen is ServerListScreen)
    //    {
    //        if (GameCanvas.loginScr == null)
    //        {
    //            GameCanvas.loginScr = new LoginScr();
    //        }
    //        GameCanvas.loginScr.switchToMe();
    //    }
    //    else if (GameCanvas.currentScreen is LoginScr)
    //    {
    //        yield return new WaitForSecondsRealtime(2f);
    //        GameCanvas.loginScr = new LoginScr();
    //        GameCanvas.loginScr.doLogin();
    //        Main.main.StartCoroutine(AutoLogin2());
    //    }

    //}

    public static bool AutoLogin()
    {
        if (autoLogin == null)
        {
            return false;
        }

        if (autoLogin.waitToNextLogin)
        {
            return true;
        }

        if (!Util.CanDoWithTime(autoLogin.lastTimeWait, 500))
        {
            return false;
        }

        if (ServerListScreen.testConnect != 2)
        {
            GameCanvas.serverScreen ??= new ServerListScreen();
            GameCanvas.serverScreen.switchToMe();
            autoLogin.lastTimeWait = mSystem.currentTimeMillis();
            return false;
        }

        if (GameCanvas.currentScreen != GameCanvas.loginScr)
        {
            GameCanvas.loginScr ??= new LoginScr();
            GameCanvas.loginScr.switchToMe();
            autoLogin.lastTimeWait = mSystem.currentTimeMillis();
            return false;
        }

        if (!autoLogin.hasSetUserPass)
        {
            Account account = autoLogin.GetAccWithUsername(accounts);
            if (account.getUsername().Length > 0)
            {
                Rms.saveRMSString("acc", account.getUsername());
                Rms.saveRMSString("pass", account.getPassword());
                if (GameCanvas.currentScreen == GameCanvas.loginScr)
                {
                    GameCanvas.loginScr.setUserPass();
                }
                autoLogin.hasSetUserPass = true;
            }
            autoLogin.lastTimeWait = mSystem.currentTimeMillis();
        }

        GameCanvas.loginScr.doLogin();
        autoLogin.waitToNextLogin = true;
        return true;
    }

    public void Update()
    {
        UpdateTouch();
        
        if (isPeanPet && mSystem.currentTimeMillis() - lastPeanPet >= 3000L)
        {
            Char pet = Char.myPetz();
            if (!pet.isDie && (Char.myPetz().cStamina <= Char.myPetz().cMaxStamina * 20 / 100
                || Char.myPetz().cHP < Char.myPetz().cHPFull * 20 / 100
                || Char.myPetz().cMP < Char.myPetz().cMPFull * 20 / 100))
            {
                GameScr.gI().doUseHP();
                lastPeanPet = mSystem.currentTimeMillis();
            }
        }

        //if (Input.GetKey("q") && SpecialSkill.gI().isnoitai)
        //{
        //    SpecialSkill.gI().isnoitai = false;
        //    GameScr.info1.addInfo("Đã Dừng", 0);
        //    if (isPaintCrackBall)
        //    {
        //        isThuongDeVip = false;
        //        isThuongDeVip = false;
        //        isThuongDeThuong = false;
        //        GameScr.info1.addInfo("Đã Dừng", 0);
        //    }
        //}

        if (isAutoPhaLe && itemPhale != null)
        {
            currPhale = GetCurrPhaLe(FindItemBagWithIndexUI(itemPhale.indexUI));
        }
        else
        {
            currPhale = -1;
        }

        if (isAutoChat && mSystem.currentTimeMillis() - lastAutoChat >= 4000L)
        {
            AutoChat();
            lastAutoChat = mSystem.currentTimeMillis();
        }

        if (isAutoChatTG && mSystem.currentTimeMillis() - lastAutoChatTG >= 30000L)
        {
            AutoChatTG();
            lastAutoChatTG = mSystem.currentTimeMillis();
        }

        //if (Mod.doBoss && mSystem.currentTimeMillis() - Mod.currDoBoss >= 1000L)
        //{
        //    Mod.DoBoss();
        //    Mod.currDoBoss = mSystem.currentTimeMillis();
        //}

        if (!TileMap.isOfflineMap() && mSystem.currentTimeMillis() - lastUpdateZones >= 1000L)
        {
            UseItemAuto();
            if (isUpdateZones)
            {
                Service.gI().openUIZone();
            }
            lastUpdateZones = mSystem.currentTimeMillis();
        }

        if (isAutoVQMM && mSystem.currentTimeMillis() - lastVQMM >= 1000L)
        {
            quayThuongDe();
            lastVQMM = mSystem.currentTimeMillis();
        }

        //Mod.AutoTTNL();

        if (autoWakeUp && mSystem.currentTimeMillis() - lastAutoWakeUp >= 1000)
        {
            AutoHoiSinh();
            lastAutoWakeUp = mSystem.currentTimeMillis();
        }

        //Mod.xd();
        //Mod.cd();
        UpdatePinnedCharFocus();
        UpdateBossHP();
        KSBoss();
        KSBossBangSkill1();

        UseSkillAuto();

        if ((focusBoss || focusBossReverse) && mSystem.currentTimeMillis() - lastFocusBoss >= 500L)
        {
            AutoFocusBoss();
            lastFocusBoss = mSystem.currentTimeMillis();
        }
        //Mod.khoaViTri();
        //Mod.gmt();
        //Mod.AutoBT();
        //Mod.AutoCTG();
        //Mod.AutoNhatXa();

        //if (Mod.isAutoVeKhu && mSystem.currentTimeMillis() - Mod.currVeKhuCu >= 20000L)
        //{
        //    Mod.currVeKhuCu = mSystem.currentTimeMillis();
        //    Mod.khuVeLai = TileMap.zoneID;
        //}

        //if (Mod.isAutoAnNho && Char.myCharz().cStamina <= 5 && mSystem.currentTimeMillis() - Mod.currAnNho >= 1000L)
        //{
        //    Mod.AnNho();
        //    Mod.currAnNho = mSystem.currentTimeMillis();
        //}

        if (autoAttack)
        {
            AutoAttack();
        }

        //if (Mod.isPKM && !Mod.isGMT && (Char.myCharz().charFocus == null || (Char.myCharz().charFocus != null && !Char.myCharz().isMeCanAttackOtherPlayer(Char.myCharz().charFocus))))
        //{
        //    for (int i = 0; i < GameScr.vCharInMap.size(); i++)
        //    {
        //        Char @char = (Char)GameScr.vCharInMap.elementAt(i);
        //        if (@char != null && Char.myCharz().isMeCanAttackOtherPlayer(@char) && !@char.isPet && !@char.isMiniPet && !@char.cName.StartsWith("$") && !@char.cName.StartsWith("#") && @char.charID >= 0)
        //        {
        //            Char.myCharz().focusManualTo(@char);
        //            return;
        //        }
        //    }
        //}

        //if (Mod.thudau && mSystem.currentTimeMillis() - Mod.currThuDau >= 500L)
        //{
        //    Mod.td();
        //    Mod.currThuDau = mSystem.currentTimeMillis();
        //}

        //if (Mod.isAutoNeBoss && mSystem.currentTimeMillis() - Mod.currNeBoss >= 5000L)
        //{
        //    Mod.NeBoss();
        //    Mod.currNeBoss = mSystem.currentTimeMillis();
        //}

        UpdateNotifTichXanh();
    }

    public void PaintButton(mGraphics g, int xAnchor, int yAnchor)
    {
        if (Main.isIPhone && isShowButton)
        {
            if (GameCanvas.currentDialog != null || ChatPopup.currChatPopup != null || GameCanvas.menu.showMenu || GameScr.gI().isPaintPopup() || GameCanvas.panel.isShow || Char.myCharz().taskMaint.taskId == 0 || ChatTextField.gI().isShow || GameCanvas.currentScreen == MoneyCharge.instance)
            {
                return;
            }

            modKeyPosX = xAnchor;
            modKeyPosY = yAnchor;

            // C button
            g.drawImage(GameScr.imgNut, xAnchor + 20, yAnchor - 26, mGraphics.HCENTER | mGraphics.VCENTER);
            mFont.tahoma_7_green2.drawString(g, "C", xAnchor + 6 + (GameScr.imgNut.getWidth() / 2), yAnchor - 47 + (GameScr.imgNut.getHeight() / 2), mGraphics.HCENTER | mGraphics.VCENTER);
            if (GameCanvas.isPointerHoldIn(xAnchor + 2, yAnchor - 41, 32, 32))
            {
                g.drawImage(GameScr.imgNutF, xAnchor + 20, yAnchor - 26, mGraphics.HCENTER | mGraphics.VCENTER);
                mFont.tahoma_7b_focus.drawString(g, "C", xAnchor + 6 + (GameScr.imgNut.getWidth() / 2), yAnchor - 46 + (GameScr.imgNut.getHeight() / 2), mGraphics.HCENTER | mGraphics.VCENTER);
            }
            // F button
            g.drawImage(GameScr.imgNut, xAnchor - 21, yAnchor + 21, mGraphics.HCENTER | mGraphics.VCENTER);
            mFont.tahoma_7_green2.drawString(g, "F", xAnchor - 35 + (GameScr.imgNut.getWidth() / 2), yAnchor + (GameScr.imgNut.getHeight() / 2), mGraphics.HCENTER | mGraphics.VCENTER);
            if (GameCanvas.isPointerHoldIn(xAnchor - 39, yAnchor + 6, 32, 32))
            {
                g.drawImage(GameScr.imgNutF, xAnchor - 21, yAnchor + 21, mGraphics.HCENTER | mGraphics.VCENTER);
                mFont.tahoma_7b_focus.drawString(g, "F", xAnchor - 35 + (GameScr.imgNut.getWidth() / 2), yAnchor + 1 + (GameScr.imgNut.getHeight() / 2), mGraphics.HCENTER | mGraphics.VCENTER);
            }
            // M button
            g.drawImage(GameScr.imgNut, xAnchor - 66, yAnchor + 62, mGraphics.HCENTER | mGraphics.VCENTER);
            mFont.tahoma_7_green2.drawString(g, "M", xAnchor - 80 + (GameScr.imgNut.getWidth() / 2), yAnchor + 41 + (GameScr.imgNut.getHeight() / 2), mGraphics.HCENTER | mGraphics.VCENTER);
            if (GameCanvas.isPointerHoldIn(xAnchor - 84, yAnchor + 47, 32, 32))
            {
                g.drawImage(GameScr.imgNutF, xAnchor - 66, yAnchor + 62, mGraphics.HCENTER | mGraphics.VCENTER);
                mFont.tahoma_7b_focus.drawString(g, "M", xAnchor - 80 + (GameScr.imgNut.getWidth() / 2), yAnchor + 42 + (GameScr.imgNut.getHeight() / 2), mGraphics.HCENTER | mGraphics.VCENTER);
            }
        }
    }

    public void Paint(mGraphics g)
    {
        int imgHPWidth = mGraphics.getImageWidth(GameScr.imgHP);
        int imgMPWidth = mGraphics.getImageWidth(GameScr.imgMP);

        // FPS
        //if (mSystem.currentTimeMillis() - lastUpdateFPS > 200L)
        //{
        //    lastFps = Mathf.RoundToInt(1f / Time.unscaledDeltaTime);
        //    lastUpdateFPS = mSystem.currentTimeMillis();
        //}
        //mFont.tahoma_7_white.drawStringBorder(g, "FPS: " + lastFps, 56 + imgMPWidth / 2, 30, mFont.LEFT, mFont.tahoma_7_grey);

        //mFont.tahoma_7_red.drawStringBorder(g, NinjaUtil.NumberTostring(Char.myCharz().cHP.ToString()), 84 + imgHPWidth / 2, 4, mFont.CENTER, mFont.tahoma_7_grey);
        //mFont.tahoma_7_blue1.drawStringBorder(g, NinjaUtil.NumberTostring(Char.myCharz().cMP.ToString()), 84 + imgMPWidth / 2, 17, mFont.CENTER, mFont.tahoma_7_grey);
        mFont.tahoma_7_red.drawStringBorder(g, NinjaUtil.NumberTostring(Panel.formatLargeNumber(Char.myCharz().cHP)), 84 + imgHPWidth / 2, 4, mFont.CENTER, mFont.tahoma_7_grey);
        mFont.tahoma_7_blue1.drawStringBorder(g, NinjaUtil.NumberTostring(Panel.formatLargeNumber(Char.myCharz().cMP)), 84 + imgMPWidth / 2, 17, mFont.CENTER, mFont.tahoma_7_grey);

        int timeX = GameCanvas.isTouch ? (GameCanvas.w <= 240 ? GameCanvas.w - 39 : GameCanvas.w - 44) : (GameCanvas.w - 4);
        mFont.tahoma_7_yellow.drawStringBorder(g, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), timeX, 6, mFont.RIGHT, mFont.tahoma_7_grey);
        int xText = 90;
        int yText = GameScr.gI().cmdMenu.y - 20;

        if (!showInfoMe)
        {
            //mFont.tahoma_7_yellow.drawStringBorder(g, "Time: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), xText, yText, mFont.LEFT, mFont.tahoma_7_grey);
            int num2 = 0;
            mFont.tahoma_7_red.drawStringBorder(g, string.Concat(new object[]
            {
                TileMap.mapName,
                " [",
                TileMap.mapID,
                "]  - Khu: ",
                TileMap.zoneID
                }), xText, yText + num2, mFont.LEFT, mFont.tahoma_7_grey);

            num2 += 10;
            mFont.tahoma_7_red.drawStringBorder(g, string.Concat(new object[]
            {
                "X: ",
                Char.myCharz().cx,
                " - Y: ",
                Char.myCharz().cy
            }), xText, yText + num2, mFont.LEFT, mFont.tahoma_7_grey);
        }

        if (isAutoPhaLe)
        {
            mFont.tahoma_7b_red.drawString(g, (itemPhale != null) ? itemPhale.template.name : "Chưa Có", GameCanvas.w / 2, 72, mFont.CENTER);
            mFont.tahoma_7b_red.drawString(g, (itemPhale != null) ? ("Số Sao : " + currPhale.ToString()) : "Số Sao : -1", GameCanvas.w / 2, 82, mFont.CENTER);
            mFont.tahoma_7b_red.drawString(g, "Số Sao Cần Đập : " + maxPhale + " Sao", GameCanvas.w / 2, 92, mFont.CENTER);
        }
        if (isAutoPhaLe || isAutoVQMM)
        {
            Item tv = FindItemBagWithIndexUI(FindItemIndex(457));
            mFont.tahoma_7b_red.drawString(g, "Ngọc Xanh : " + NinjaUtil.getMoneys((long)Char.myCharz().luong) + " Ngọc Hồng : " + NinjaUtil.getMoneys(Char.myCharz().luongKhoa), GameCanvas.w / 2, 102, mFont.CENTER);
            mFont.tahoma_7b_red.drawString(g, string.Concat(new object[]
            {
                "Vàng : ",
                NinjaUtil.getMoneys(Char.myCharz().xu),
                " Thỏi Vàng : ",
                tv == null ? 0 : tv.quantity
            }), GameCanvas.w / 2, 112, mFont.CENTER);
        }

        //if (Mod.isPKM && !Mod.isGMT && (Char.myCharz().charFocus == null || (Char.myCharz().charFocus != null && !Char.myCharz().isMeCanAttackOtherPlayer(Char.myCharz().charFocus))))
        //{
        //    for (int i = 0; i < GameScr.vCharInMap.size(); i++)
        //    {
        //        Char @char = (Char)GameScr.vCharInMap.elementAt(i);
        //        if (@char != null && Char.myCharz().isMeCanAttackOtherPlayer(@char) && !@char.isPet && !@char.isMiniPet && !@char.cName.StartsWith("$") && !@char.cName.StartsWith("#") && @char.charID >= 0)
        //        {
        //            Char.myCharz().focusManualTo(@char);
        //            return;
        //        }
        //    }
        //}

        if (showInfoMe)
        {
            if (mSystem.currentTimeMillis() - lastUpdateInfoMe > 3000L)
            {
                Service.gI().petInfo();
                lastUpdateInfoMe = mSystem.currentTimeMillis();
            }

            int num = 10;
            int numy = 64;
            mFont.tahoma_7b_yellow.drawStringBorder(g, "Sư Phụ :", xText, yText, mFont.LEFT, mFont.tahoma_7_grey);
            mFont.tahoma_7_white.drawStringBorder(g, "SM: " + NinjaUtil.getMoneys(Char.myCharz().cPower), xText, yText + num, mFont.LEFT, mFont.tahoma_7_grey);
            mFont.tahoma_7_white.drawStringBorder(g, "TN: " + NinjaUtil.getMoneys(Char.myCharz().cTiemNang), xText, yText + 2 * num, mFont.LEFT, mFont.tahoma_7_grey);
            mFont.tahoma_7_white.drawStringBorder(g, "SĐ: " + NinjaUtil.getMoneys(Char.myCharz().cDamFull), xText, yText + 3 * num, mFont.LEFT, mFont.tahoma_7_grey);
            mFont.tahoma_7_white.drawStringBorder(g, "Giáp: " + NinjaUtil.getMoneys(Char.myCharz().cDefull), xText, yText + 4 * num, mFont.LEFT, mFont.tahoma_7_grey);

            xText += GameCanvas.w / 8;

            mFont.tahoma_7b_yellow.drawStringBorder(g, "Đệ Tử :", xText - numy, yText + numy, mFont.LEFT, mFont.tahoma_7_grey);
            mFont.tahoma_7_white.drawStringBorder(g, "SM: " + NinjaUtil.getMoneys(Char.myPetz().cPower), xText - numy , yText + num + numy, mFont.LEFT, mFont.tahoma_7_grey);
            mFont.tahoma_7_white.drawStringBorder(g, "TN: " + NinjaUtil.getMoneys(Char.myPetz().cTiemNang), xText - numy, yText + 2 * num + numy, mFont.LEFT, mFont.tahoma_7_grey);
            mFont.tahoma_7_white.drawStringBorder(g, "SĐ: " + NinjaUtil.getMoneys(Char.myPetz().cDamFull), xText - numy, yText + 3 * num + numy, mFont.LEFT, mFont.tahoma_7_grey);
            mFont.tahoma_7_white.drawStringBorder(g, "HP : " + NinjaUtil.getMoneys(Char.myPetz().cHP), xText - numy, yText + 4 * num + numy, mFont.LEFT, mFont.tahoma_7_grey);
            mFont.tahoma_7_white.drawStringBorder(g, "MP : " + NinjaUtil.getMoneys(Char.myPetz().cMP), xText - numy, yText + 5 * num + numy , mFont.LEFT, mFont.tahoma_7_grey);
            mFont.tahoma_7_white.drawStringBorder(g, "Giáp: " + NinjaUtil.getMoneys(Char.myPetz().cDefull), xText - numy, yText + 6 * num + numy, mFont.LEFT, mFont.tahoma_7_grey);
        }

        if (notifBoss)
        {
            int numX = 38;
            for (int i = 0; i < bossNotif.size(); i++)
            {
                ((ShowBoss)bossNotif.elementAt(i)).PaintBoss(g, GameCanvas.w - 2, numX, mFont.RIGHT);
                numX += 10;
            }
        }

        if (showCharsInMap)
        {
            int numX = GameCanvas.w - 130;
            int numY = notifBoss ? 92 : 50;
            charsInMap.removeAllElements();
            for (int i = 0; i < GameScr.vCharInMap.size(); i++)
            {
                if (i > 15 || numY > GameScr.yHP - 20)
                {
                    g.fillRect(numX - 2, numY + 1, 150, 10, 2721889, 90);
                    mFont.tahoma_7_white.drawStringBorder(g, string.Concat(new object[]
                    {
                    i + 1,
                    " ..."
                    }), numX, numY, mFont.LEFT, mFont.tahoma_7_grey);
                    break;
                }
                Char char6 = (Char)GameScr.vCharInMap.elementAt(i);
                if (char6 != null && char6.cName != null && char6.cName.Length > 0
                    && !char6.isMiniPet // Minipet
                    && char6.cName.ToLower() != "trọng tài")
                {
                    g.fillRect(numX - 2, numY + 1, 150, 10, 2721889, 90);
                    string[] str = new string[]
                        {
                        (i + 1) < 10 ? "0" : "",
                        (i + 1).ToString(),
                        ". [",
                        CharGender(char6),
                        "] ",
                        char6.cName,
                        " [ ",
                        NinjaUtil.getMoneys(char6.cHP).ToString(),
                        " ]"
                        };

                    // Player focus
                    if (char6 == Char.myCharz().charFocus)
                    {
                        mFont.tahoma_7_yellow.drawStringBorder(g, string.Concat(str), numX, numY, mFont.LEFT, mFont.tahoma_7_grey);
                    }
                    // Boss
                    else if (char6.charID < 0 && char6.charID > -1000 && char6.charID != -114)
                    {
                        mFont.tahoma_7_red.drawStringBorder(g, string.Concat(str), numX, numY, mFont.LEFT, mFont.tahoma_7_grey);
                    }
                    // Same clan
                    else if (Char.myCharz().clan != null && char6.clanID == Char.myCharz().clan.ID)
                    {
                        mFont.tahoma_7_green.drawStringBorder(g, string.Concat(str), numX, numY, mFont.LEFT, mFont.tahoma_7_grey);
                    }
                    // Others
                    else
                    {
                        mFont.tahoma_7_white.drawStringBorder(g, string.Concat(str), numX, numY, mFont.LEFT, mFont.tahoma_7_grey);
                    }

                    charsInMap.addElement(char6);
                    numY += 10;
                }
            }
        }

        int num4 = 70;
        Char charFocus = Char.myCharz().charFocus;
        if (charFocus != null && Char.myCharz().isMeCanAttackOtherPlayer(charFocus))
        {
            mFont.tahoma_7b_red.drawStringBorder(g, string.Concat(new object[]
            {
                        charFocus.cName,
                        " [",
                        NinjaUtil.getMoneys(charFocus.cHP),
                        " / ",
                        NinjaUtil.getMoneys(charFocus.cHPFull),
                        "] [",
                        CharGender(charFocus),
                        "]"
            }), GameCanvas.w / 2, num4, mFont.CENTER, mFont.tahoma_7_grey);
            num4 += 10;
            if (charFocus.protectEff)
            {
                mFont.tahoma_7b_red.drawString(g, "Đang khiên năng lượng", GameCanvas.w / 2, num4, mFont.CENTER);
                num4 += 10;
            }
            if (charFocus.isMonkey == 1)
            {
                mFont.tahoma_7b_red.drawString(g, "Đang biến khỉ", GameCanvas.w / 2, num4, mFont.CENTER);
                num4 += 10;
            }
            if (charFocus.sleepEff)
            {
                mFont.tahoma_7b_red.drawString(g, "Bị thôi miên", GameCanvas.w / 2, num4, mFont.CENTER);
                num4 += 10;
            }
            if (charFocus.holdEffID != 0)
            {
                mFont.tahoma_7b_red.drawString(g, "Bị trói", GameCanvas.w / 2, num4, mFont.CENTER);
                num4 += 10;
            }
            if (charFocus.isFreez)
            {
                mFont.tahoma_7b_red.drawString(g, "Bị TDHS: " + charFocus.freezSeconds.ToString(), GameCanvas.w / 2, num4, mFont.CENTER);
                num4 += 10;
            }
            if (charFocus.blindEff)
            {
                mFont.tahoma_7b_red.drawString(g, "Bị choáng", GameCanvas.w / 2, num4, mFont.CENTER);
                num4 += 10;
            }
        }

        if ((isKSBoss || isKSBossBangSkill1) && showKSBossHud && isSmartKSBoss && trackedBossCharId != 0)
        {
            string phaseLabel;
            mFont phaseFont;
            if (ksBossPhase == KSBossPhase.Execute)
            {
                phaseLabel = "[KS: KẾT LIỄU!]";
                phaseFont = mFont.tahoma_7b_red;
            }
            else if (ksBossPhase == KSBossPhase.PreCast)
            {
                phaseLabel = "[KS: CHUẨN BỊ]";
                phaseFont = mFont.tahoma_7_yellow;
            }
            else
            {
                phaseLabel = "[KS: THEO DÕI]";
                phaseFont = mFont.tahoma_7_green;
            }

            int pingInt = (int)System.Math.Round(estimatedPingMs);
            int jitInt = (int)System.Math.Round(estimatedPingJitterMs);
            int tCastInt = (int)System.Math.Round(lastTCastRealMs);
            int tBufInt = (int)System.Math.Round(lastTBufferMs);
            string warnTag = (lastHasImminentRivalUlt ? " [!ULT ĐỊCH]" : (lastInDangerZone ? " [!NGUY HIỂM]" : ""));

            string line1 = phaseLabel + " Ping:" + pingInt + "±" + jitInt + "ms | Tcast:" + tCastInt + "ms (buf:" + tBufInt + ")" + warnTag;
            phaseFont.drawStringBorder(g, line1, GameCanvas.w / 2, num4, mFont.CENTER, mFont.tahoma_7_grey);
            num4 += 10;

            string ttkStr;
            if (double.IsInfinity(lastTtkZeroMs) || double.IsNaN(lastTtkZeroMs) || lastTtkZeroMs > 999000.0)
            {
                ttkStr = "--";
            }
            else if (lastTtkZeroMs < 1000.0)
            {
                ttkStr = ((int)System.Math.Round(lastTtkZeroMs)) + "ms";
            }
            else
            {
                ttkStr = (lastTtkZeroMs / 1000.0).ToString("0.00") + "s";
            }

            string dpsStr = NinjaUtil.getMoneys((long)lastDpsEffective);
            string dmgStr = NinjaUtil.getMoneys(lastEstimatedMyDmg);
            double multShow = System.Math.Max(lastBurstRatio, lastSafetyMultiplier);
            string line2 = "DPS:" + dpsStr + "/s (x" + multShow.ToString("0.0") + " | " + lastActiveAttackersCount + "ng) | TTK:" + ttkStr + " | Dame:" + dmgStr;
            mFont.tahoma_7_white.drawStringBorder(g, line2, GameCanvas.w / 2, num4, mFont.CENTER, mFont.tahoma_7_grey);
        }

        if (lineToBoss)
        {
            for (int i = 0; i < GameScr.vCharInMap.size(); i++)
            {
                Char @char = (Char)GameScr.vCharInMap.elementAt(i);
                if (@char != null && @char.cTypePk == 5 && !@char.cName.StartsWith("Đ"))
                {
                    g.setColor(Color.red);
                    g.drawLine(Char.myCharz().cx - GameScr.cmx, Char.myCharz().cy - GameScr.cmy, @char.cx - GameScr.cmx, @char.cy - GameScr.cmy);
                }
            }
        }

        if (TileMap.mapID != 51 && TileMap.mapID != 52 && TileMap.mapID != 113 && TileMap.mapID != 129 && TileMap.mapID != 165)
        {
            //g.drawImage(SplashScr.imgLogo, GameCanvas.w / 2, 25, 3);

            int id = GameCanvas.gameTick / 4 % 30;
            if (logos[id] != null)
            {
                int imgW = logos[id].getWidth() * mGraphics.zoomLevel / 4;
                int imgH = logos[id].getHeight() * mGraphics.zoomLevel / 4;
                g.drawImageScale(logos[id], (GameCanvas.w - imgW) / 2, -5, imgW, imgH);//chinh logo
            }

            //if (logo != null)
            //{
            //    int imgW = logo.getWidth() * mGraphics.zoomLevel / 4;
            //    int imgH = logo.getHeight() * mGraphics.zoomLevel / 4;
            //    g.drawImageScale(logo, (GameCanvas.w - imgW) / 2, -5, imgW, imgH);//chinh logo
            //}
        }

        g.drawImage(GameScr.imgModFunc, GameScr.imgPanel.getWidth() + 20, 15, 3);

        PaintPlayerTichXanh(g);
    }

    public void perform(int idAction, object p)
    {
        switch (idAction)
        {
            case 1:
                string notif;
                bool success = int.TryParse((string)p, out int mapId);
                if (success)
                {
                    XmapController.StartRunToMapId(mapId);
                    notif = "Di chuyển đến boss ở MAP " + mapId;
                }
                else
                {
                    notif = "Địa điểm không hợp lệ!";
                }
                GameScr.info1.addInfo(notif, 0);
                break;
            case 2:
                GameScr.info1.addInfo("Đã huỷ di chuyển đến Boss", 0);
                break;
            case 8:
                break;
            case 16:
                MyVector menuPet = new();
                menuPet.addElement(new Command(isPeanPet ? "Buff đậu cho đệ [Bật]" : "Buff đậu cho đệ [Tắt]", 17));
                GameCanvas.menu.startAt(menuPet, 4);
                break;
            case 17:
                isPeanPet = !isPeanPet;
                GameScr.info1.addInfo("Buff đậu cho đệ " + (isPeanPet ? "[Bật]" : "[Tắt]"), 0);
                break;
            case 105:
                {
                    MyVector menuSkills = new();
                    for (int i = 0; i < Char.myCharz().vSkill.size(); i++)
                    {
                        Skill skill = (Skill)Char.myCharz().vSkill.elementAt(i);
                        if (skill == null || skill.template == null) continue;
                        bool selected = IsSkillAutoSelected(skill.template.id);
                        string caption = skill.template.name + "\n[" + (i + 1) + "]" + (selected ? " [Bật]" : "");
                        menuSkills.addElement(new Command(caption, 340, skill));
                    }
                    menuSkills.addElement(new Command(isAutoSkill ? "Tắt Auto\nSkill" : "Bật Auto\nSkill", 341));
                    menuSkills.addElement(new Command("Xóa chọn\nTất cả", 342));
                    GameCanvas.menu.startAt(menuSkills, 4);
                }
                break;
            case 340:
                if (p is Skill chosenSkill && chosenSkill.template != null)
                {
                    int idx = listSkillsAuto.FindIndex(s => s.template != null && s.template.id == chosenSkill.template.id);
                    if (idx >= 0)
                    {
                        listSkillsAuto.RemoveAt(idx);
                        GameScr.info1.addInfo("Đã bỏ skill: " + chosenSkill.template.name, 0);
                        if (listSkillsAuto.Count == 0)
                        {
                            isAutoSkill = false;
                        }
                    }
                    else
                    {
                        listSkillsAuto.Add(chosenSkill);
                        isAutoSkill = true;
                        GameScr.info1.addInfo("Đã chọn Auto Skill: " + chosenSkill.template.name, 0);
                    }
                    perform(105, null);
                }
                break;
            case 341:
                if (!isAutoSkill && listSkillsAuto.Count == 0)
                {
                    GameScr.info1.addInfo("Vui lòng chọn ít nhất 1 skill!", 0);
                    perform(105, null);
                }
                else
                {
                    isAutoSkill = !isAutoSkill;
                    GameScr.info1.addInfo("Auto Skill: " + (isAutoSkill ? "Bật (" + listSkillsAuto.Count + " skill)" : "Tắt"), 0);
                }
                break;
            case 342:
                listSkillsAuto.Clear();
                isAutoSkill = false;
                GameScr.info1.addInfo("Đã xóa tất cả skill đã chọn!", 0);
                perform(105, null);
                break;
            case 31:
                MyVector menuBoMong = new();
                menuBoMong.addElement(new Command(isAutoBoMong ? "Auto Bò Mộng [Đang Bật - Bấm để Tắt]" : "Bắt đầu Auto Bò Mộng", 330));
                menuBoMong.addElement(new Command("Loại NV: " + (autoBoMongTaskType == 0 ? "Nhiệm vụ hàng ngày" : "Nhiệm vụ tu luyện"), 331));
                if (autoBoMongTaskType == 1)
                {
                    menuBoMong.addElement(new Command("Cấp độ tu luyện: Level " + autoBoMongLevel, 333));
                }
                menuBoMong.addElement(new Command("Đến Bò Mộng (Rừng Karin)", 332));
                GameCanvas.menu.startAt(menuBoMong, 4);
                break;
            case 330:
                ToggleAutoBoMong();
                break;
            case 331:
                autoBoMongTaskType = (autoBoMongTaskType == 0) ? 1 : 0;
                GameScr.info1.addInfo("Đã đổi loại NV Bò Mộng: " + (autoBoMongTaskType == 0 ? "Hàng ngày" : "Tu luyện (Level " + autoBoMongLevel + ")"), 0);
                perform(31, null);
                break;
            case 333:
                autoBoMongLevel = (autoBoMongLevel % 5) + 1;
                GameScr.info1.addInfo("Đã chọn Tu luyện: Level " + autoBoMongLevel, 0);
                perform(31, null);
                break;
            case 332:
                XmapController.StartRunToMapId(47);
                GameScr.info1.addInfo("Đang di chuyển đến Bò Mộng (Rừng Karin)...", 0);
                break;
            case 32:
                MyVector myVector1 = new();
                myVector1.addElement(new Command("Thông báo BOSS", 46));
                myVector1.addElement(new Command(lineToBoss ? "Kẻ đường tới BOSS [Bật]" : "Đường kẻ tới BOSS [Tắt]", 47));
                myVector1.addElement(new Command(focusBoss ? "Focus BOSS [Bật]" : "Focus BOSS [Tắt]", 52));
                myVector1.addElement(new Command(focusBossReverse ? "Focus BOSS\nNgược [Bật]" : "Focus BOSS\nNgược [Tắt]", 355));
                myVector1.addElement(new Command(isKSBossBangSkill1 ? "KS Boss Skill 1 [Bật]" : "KS Boss Skill 1 [Tắt]", 350));
                myVector1.addElement(new Command(isKSBoss ? "KS Boss 3 chiêu [Bật]" : "KS Boss 3 chiêu [Tắt]", 351));
                myVector1.addElement(new Command(isSmartKSBoss ? "Smart Last-Hit [Bật]" : "Smart Last-Hit [Tắt]", 353));
                myVector1.addElement(new Command("T_buffer KS\n(" + GetKSBufferText() + ")", 354));
                myVector1.addElement(new Command("HP KS Boss\n(" + GetKSBossThresholdText() + ")", 352));
                GameCanvas.menu.startAt(myVector1, 4);
                break;
            case 350:
                isKSBoss = false;
                isKSBossBangSkill1 = !isKSBossBangSkill1;
                if (!isKSBossBangSkill1) ResetKSBossTracker();
                GameScr.info1.addInfo("KS Boss Skill 1: " + (isKSBossBangSkill1 ? "Bật (" + (isSmartKSBoss ? "Smart TTK" : GetKSBossThresholdText()) + ")" : "Tắt"), 0);
                break;
            case 351:
                isKSBossBangSkill1 = false;
                isKSBoss = !isKSBoss;
                if (!isKSBoss) ResetKSBossTracker();
                GameScr.info1.addInfo("KS Boss 3 chiêu: " + (isKSBoss ? "Bật (" + (isSmartKSBoss ? "Smart TTK" : GetKSBossThresholdText()) + ")" : "Tắt"), 0);
                break;
            case 352:
                MyChatTextField(ChatTextField.gI(), "Nhập HP KS Boss", "VD: 50m, 10%, 0");
                ChatTextField.gI().tfChat.setIputType(TField.INPUT_TYPE_ANY);
                break;
            case 353:
                isSmartKSBoss = !isSmartKSBoss;
                if (!isSmartKSBoss) ResetKSBossTracker();
                GameScr.info1.addInfo("Smart Last-Hit (TTK + Pre-cast): " + (isSmartKSBoss ? "Bật" : "Tắt (Spam thường)"), 0);
                break;
            case 354:
                MyChatTextField(ChatTextField.gI(), "Nhập T_buffer KS Boss", "auto hoặc 50-200");
                ChatTextField.gI().tfChat.setIputType(TField.INPUT_TYPE_ANY);
                break;
            case 355:
                focusBoss = false;
                focusBossReverse = !focusBossReverse;
                if (focusBossReverse)
                {
                    AutoFocusBoss();
                }
                GameScr.info1.addInfo("Focus BOSS Ngược (Dưới -> Trên) " + (focusBossReverse ? "[Bật]" : "[Tắt]"), 0);
                break;
            // Goback
            case 38:
                PickMob.mapGoback = TileMap.mapID;
                PickMob.zoneGoback = TileMap.zoneID;
                PickMob.xGoback = Char.myCharz().cx;
                PickMob.yGoback = Char.myCharz().cy;

                PickMob.isGoBack = !PickMob.isGoBack;
                if (PickMob.isGoBack)
                {
                    GameScr.info1.addInfo(string.Concat(new object[]
                    {
                        "Map Goback: ",
                        TileMap.mapName,
                        " | Khu: ",
                        TileMap.zoneID
                    }), 0);
                    GameScr.info1.addInfo(string.Concat(new object[]
                    {
                        "Tọa độ X: ",
                        PickMob.xGoback,
                        " | Y: ",
                        PickMob.yGoback
                    }), 0);
                    if (Char.myCharz().cHP <= 0 || Char.myCharz().statusMe == 14)
                    {
                        Service.gI().returnTownFromDead();
                        new Thread(new ThreadStart(PickMob.GoBack)).Start();
                    }
                }
                GameScr.info1.addInfo("Goback tọa độ " + (PickMob.isGoBack ? "[Bật]" : "[Tắt]"), 0);
                break;
            case 42:
                autoAttack = !autoAttack;
                GameScr.info1.addInfo("Tự đánh " + (autoAttack ? "[Bật]" : "[Tắt]"), 0);
                break;
            // Ne sieu quai
            case 43:
                PickMob.neSieuQuai = !PickMob.neSieuQuai;
                GameScr.info1.addInfo("Né siêu quái " + (PickMob.neSieuQuai ? "[Bật]" : "[Tắt]"), 0);
                break;
            // Tan sat
            case 44:
                PickMob.tsPlayer = false;
                PickMob.tanSat = p != null ? (bool)p : !PickMob.tanSat;
                GameScr.info1.addInfo("Tàn sát " + (PickMob.tanSat ? "[Bật]" : "[Tắt]"), 0);
                break;
            // Menu train
            case 45:
                MyVector myVector = new();
                MyVector mobIds = new MyVector();
                for (int i = 0; i < GameScr.vMob.size(); i++)
                {
                    Mob mob = (Mob)GameScr.vMob.elementAt(i);
                    if (GameScr.gI().isMeCanAttackMob(mob) && !mobIds.contains(mob.templateId) && !PickMob.TypeMobsTanSat.Contains(mob.templateId))
                    {
                        mobIds.addElement(mob.templateId);
                        myVector.addElement(new Command("Tàn sát " + mob.getTemplate().name, 49, mob));
                    }
                }
                myVector.addElement(new Command(PickMob.tanSat ? "Tàn sát [Bật]" : "Tàn sát [Tắt]", 44));
                myVector.addElement(new Command(PickMob.tsPlayer ? "Tàn sát\nngười [Bật]" : "Tàn sát\nngười [Tắt]", 48));
                myVector.addElement(new Command(autoAttack ? "Tự đánh [Bật]" : "Tự đánh [Tắt]", 42));
                myVector.addElement(new Command(PickMob.neSieuQuai ? "Né siêu quái [Bật]" : "Né siêu quái [Tắt]", 43));
                myVector.addElement(new Command(PickMob.vuotDiaHinh ? "Vượt địa hình [Bật]" : "Vượt địa hình [Tắt]", 76));
                myVector.addElement(new Command(PickMob.telePem ? "Dịch chuyển\n[Bật]" : "Dịch chuyển\n[Tắt]", 80));
                myVector.addElement(new Command(PickMob.isGoBack ? "Goback Tọa Độ [Bật]" : "Goback Tọa Độ [Tắt]", 38));
                myVector.addElement(new Command("Xoá danh sách tàn sát", 51));
                GameCanvas.menu.startAt(myVector, 4);
                break;
            case 46:
                GameCanvas.panel.setTypeBoss();
                GameCanvas.panel.show();
                break;
            case 47:
                lineToBoss = !lineToBoss;
                GameScr.info1.addInfo("Kẻ đường tới BOSS " + (lineToBoss ? "[Bật]" : "[Tắt]"), 0);
                break;
            // Tan sat nguoi
            case 48:
                PickMob.tanSat = false;
                PickMob.tsPlayer = p != null ? (bool)p : !PickMob.tsPlayer;
                GameScr.info1.addInfo("Tàn sát người " + (PickMob.tsPlayer ? "[Bật]" : "[Tắt]"), 0);
                break;
            case 49:
                Mob mobType = (Mob)p;
                if (!PickMob.TypeMobsTanSat.Contains(mobType.templateId))
                {
                    PickMob.TypeMobsTanSat.Add(mobType.templateId);
                }
                GameScr.info1.addInfo("Tàn sát " + mobType.getTemplate().name, 0);
                perform(44, true);
                break;
            case 51:
                PickMob.TypeMobsTanSat.Clear();
                GameScr.info1.addInfo("Đã xoá danh sách quái tàn sát!", 0);
                break;
            case 52:
                focusBossReverse = false;
                focusBoss = !focusBoss;
                if (focusBoss)
                {
                    AutoFocusBoss();
                }
                GameScr.info1.addInfo("Focus BOSS (Trên -> Dưới) " + (focusBoss ? "[Bật]" : "[Tắt]"), 0);
                break;
            case 53:
                MyVector menuOthers = new();
                menuOthers.addElement(new Command("Tốc độ\nGame", 54));
                menuOthers.addElement(new Command("Tự động\nChat " + (isAutoChat ? "[Bật]" : "[Tắt]"), 55));
                menuOthers.addElement(new Command("Tự động\nChat Thế\nGiới " + (isAutoChatTG ? "[Bật]" : "[Tắt]"), 56));
                menuOthers.addElement(new Command("Load ô\nskill", 57));
                menuOthers.addElement(new Command("Gõ Tiếng\nViệt " + (ChatTextField.isVietnameseTelex ? "[Bật]" : "[Tắt]"), 61));
                menuOthers.addElement(new Command(isPlayingMusic ? "Tắt nhạc" : "Bật nhạc", 60));
                GameCanvas.menu.startAt(menuOthers, 4);
                break;
            case 54:
                MyChatTextField(ChatTextField.gI(), "Nhập tốc độ game", "1 đến 10");
                break;
            case 55:
                isAutoChat = !isAutoChat;
                GameScr.info1.addInfo("Tự động chat " + (isAutoChat ? "[Bật]" : "[Tắt]"), 0);
                break;
            case 56:
                isAutoChatTG = !isAutoChatTG;
                GameScr.info1.addInfo("Tự động chat thế giới " + (isAutoChatTG ? "[Bật]" : "[Tắt]"), 0);
                break;
            case 57:
                LoadSkillToScreen();
                GameScr.info1.addInfo("Đã load ô skill", 0);
                break;
            case 60:
                Sound.PlayMusic(UnityEngine.Random.Range(0, 3));
                Debug.Log("Music " + musics.Count);
                GameScr.info1.addInfo("Đã bật trình phát nhạc", 0);
                break;
            case 61:
                ChatTextField.isVietnameseTelex = !ChatTextField.isVietnameseTelex;
                Rms.saveRMSInt("isVietnameseTelex", ChatTextField.isVietnameseTelex ? 1 : 0);
                GameScr.info1.addInfo("Gõ Tiếng Việt (Telex): " + (ChatTextField.isVietnameseTelex ? "[Bật]" : "[Tắt]"), 0);
                break;
            // Vuot dia hinh
            case 76:
                PickMob.vuotDiaHinh = !PickMob.vuotDiaHinh;
                GameScr.info1.addInfo("Vượt địa hình " + (PickMob.vuotDiaHinh ? "[Bật]" : "[Tắt]"), 0);
                break;
            // Dich chuyen danh quai
            case 80:
                PickMob.telePem = !PickMob.telePem;
                GameScr.info1.addInfo("Dịch chuyển đến quái\n" + (PickMob.telePem ? "[Bật]" : "[Tắt]"), 0);
                break;
            case 89:
                MyVector menuAutoPick = new();
                menuAutoPick.addElement(new Command("Tự động nhặt " + (PickMob.IsAutoPickItems ? "[Bật]" : "[Tắt]"), 90));
                menuAutoPick.addElement(new Command("Nhặt tất cả " + (PickMob.IsPickItemsAll ? "[Bật]" : "[Tắt]"), 91));
                menuAutoPick.addElement(new Command("Nhặt xa\n" + (PickMob.IsPickItemsDis ? "[Bật]" : "[Tắt]"), 92));
                GameCanvas.menu.startAt(menuAutoPick, 4);
                break;
            case 90:
                PickMob.IsAutoPickItems = !PickMob.IsAutoPickItems;
                GameScr.info1.addInfo("Tự động nhặt " + (PickMob.IsAutoPickItems ? "[Bật]" : "[Tắt]"), 0);
                break;
            case 91:
                PickMob.IsPickItemsAll = !PickMob.IsPickItemsAll;
                GameScr.info1.addInfo("Nhặt tất cả " + (PickMob.IsPickItemsAll ? "[Bật]" : "[Tắt]"), 0);
                break;
            case 92:
                PickMob.IsPickItemsDis = !PickMob.IsPickItemsDis;
                GameScr.info1.addInfo("Nhặt xa " + (PickMob.IsPickItemsDis ? "[Bật]" : "[Tắt]"), 0);
                break;
            case 100:
                string str = (string)p;
                int.TryParse(str.Split("-")[0], out indexAutoPoint);
                bool.TryParse(str.Split("-")[1], out autoPointForPet);
                GameCanvas.panel.hideNow();
                MyChatTextField(ChatTextField.gI(), "Tăng đến mức", "VD: 220000");
                break;
            case 101:
                isOpenAccMAnager = true;
                break;
            case 102:
                Account account = (Account)p;
                Rms.saveRMSString("acc", account.getUsername());
                Rms.saveRMSString("pass", account.getPassword());
                if (GameCanvas.loginScr != null && GameCanvas.currentScreen == GameCanvas.loginScr)
                {
                    GameCanvas.loginScr.setUserPass();
                }
                isOpenAccMAnager = false;
                break;
            case 103:
                int index = accounts.IndexOf((Account)p);
                accounts.RemoveAt(index);
                cmdsChooseAcc.RemoveAt(index);
                cmdsDelAcc.RemoveAt(index);
                SaveAcc();
                break;
            case 104:
                isOpenAccMAnager = false;
                break;
            case 500:
            case 501:
                AddOrRemoveAutoItem((Item)p, idAction == 500);
                break;
            // Menu XMAP
            case 883:
                XmapController.ShowXmapMenu();
                break;
        }
    }

    public void AutoBuyItem(int num, Item itemBuy)
    {
        new Thread(() =>
        {
            for (int i = 0; i < num; i++)
            {
                Service.gI().buyItem(3, itemBuy.template.id, 0);
                Thread.Sleep(200);
            }
            GameScr.info1.addInfo("Đã mua xong " + num + " " + itemBuy.template.name, 0);
        }).Start();
    }

    private void AddOrRemoveAutoItem(Item item, bool isAdd)
    {
        if (isAdd)
        {
            listItemAuto.Add(new ItemAuto(item.template.iconID, item.template.id));
            GameScr.info1.addInfo("Đã thêm " + item.template.name + " vào Auto Item", 0);
        }
        else
        {
            foreach (ItemAuto itemAuto in listItemAuto)
            {
                if (itemAuto.iconID == item.template.iconID && itemAuto.id == item.template.id)
                {
                    listItemAuto.Remove(itemAuto);
                    GameScr.info1.addInfo("Đã xóa " + item.template.name + " khỏi Auto Item", 0);
                    break;
                }
            }
        }
    }

    public void DoDoubleClickToObj(IMapObject obj)
    {
        if ((obj.Equals(Char.myCharz().npcFocus) || GameScr.gI().mobCapcha == null) && !GameScr.gI().checkClickToBotton(obj))
        {
            GameScr.gI().checkEffToObj(obj, false);
            Char.myCharz().cancelAttack();
            Char.myCharz().currentMovePoint = null;
            Char.myCharz().cvx = (Char.myCharz().cvy = 0);
            obj.stopMoving();
            GameScr.gI().auto = 10;
            GameScr.gI().doFire(isFireByShortCut: false, skipWaypoint: true);
            GameScr.gI().clickToX = obj.getX();
            GameScr.gI().clickToY = obj.getY();
            GameScr.gI().clickOnTileTop = false;
            GameScr.gI().clickMoving = true;
            GameScr.gI().clickMovingRed = true;
            GameScr.gI().clickMovingTimeOut = 20;
            GameScr.gI().clickMovingP1 = 30;
        }
    }

    public void MyChatTextField(ChatTextField chatTField, string strChat, string strName)
    {
        chatTField.strChat = strChat;
        chatTField.tfChat.name = strName;
        chatTField.to = string.Empty;
        chatTField.isShow = true;
        chatTField.tfChat.isFocus = true;
        chatTField.tfChat.setIputType(TField.INPUT_TYPE_NUMERIC);
        chatTField.tfChat.setMaxTextLenght(10);
        if (!Main.isPC)
        {
            chatTField.startChat(GameCanvas.panel, string.Empty);
        }
        else if (GameCanvas.isTouch)
        {
            chatTField.tfChat.doChangeToTextBox();
        }
    }

    public void ChangeGameSpeed(string strSpeed)
    {
        bool success = int.TryParse(strSpeed, out int speed);
        if (success && speed > 0 && speed <= 100)
        {
            Time.timeScale = speed;
            GameScr.info1.addInfo("Tốc độ game: " + speed, 0);
        }
        else
        {
            GameScr.info1.addInfo("Chỉ nhập số từ 1 đến 100", 0);
        }
    }

    public void TeleportToPlayer(int charID)
    {
        Service.gI().gotoPlayer(charID);
    }

    public void AddNotifTichXanh(string notif)
    {
        listNotifTichXanh.addElement(notif);
        if (!startChat)
        {
            int halfW = GameCanvas.w / 2;
            startChat = true;
            xNotif = halfW + halfW / 2;
            lastUpdateNotif = mSystem.currentTimeMillis();
        }
    }

    private void PaintPlayerTichXanh(mGraphics g)
    {
        if (listNotifTichXanh.size() != 0)
        {
            string st = (string)listNotifTichXanh.elementAt(0);
            int halfW = GameCanvas.w / 2;
            g.setClip(halfW - halfW / 3, 50, halfW / 3 * 2, 12);
            g.fillRect(halfW - halfW / 3, 50, halfW / 3 * 2, 12, 0, 60);
            mFont.tahoma_7_yellow.drawStringBorder(g, st, xNotif, 50, 0, mFont.tahoma_7_grey);
            PaintTicks(g, xNotif - 12, 51);
        }
    }

    private void UpdateNotifTichXanh()
    {
        if (!startChat || mSystem.currentTimeMillis() - lastUpdateNotif < 10)
        {
            return;
        }
        xNotif -= 1;
        string strChat = (string)listNotifTichXanh.elementAt(0);
        lastUpdateNotif = mSystem.currentTimeMillis();
        if (xNotif < GameCanvas.w / 2 - 100 - mFont.tahoma_7_yellow.getWidth(strChat))
        {
            xNotif = GameCanvas.w / 2 + 100;
            listNotifTichXanh.removeElementAt(0);
            if (listNotifTichXanh.size() == 0)
            {
                startChat = false;
            }
        }
    }

    public void SetAutoIntrinsic(int param)
    {
        if (curSelectIntrinsic.Length > 0)
        {
            bool success = int.TryParse(curSelectIntrinsic.Split("đến ")[1].Split("%")[0], out int maxParam);
            if (success && param > 0 && param <= maxParam)
            {
                paramIntrinsic = param;
                if (curSelectIntrinsic.Contains("+"))
                {
                    curSelectIntrinsic = curSelectIntrinsic.Split("+")[0].Trim();
                }
                else if (curSelectIntrinsic.Contains("dưới"))
                {
                    curSelectIntrinsic = curSelectIntrinsic.Split("dưới ")[0].Trim();
                }
                else
                {
                    paramIntrinsic = -1;
                    curSelectIntrinsic = "";
                    GameScr.info1.addInfo("Có lỗi xảy ra, vui lòng liên hệ ADMIN!", 0);
                    return;
                }
                new Thread(new ThreadStart(DoAutoIntrinsic)).Start();
            }
            else
            {
                GameScr.info1.addInfo("Chỉ số đã chọn không đúng! (0)", 0);
            }
        }
        else
        {
            GameScr.info1.addInfo("Chỉ số đã chọn không đúng! (1)", 0);
        }
    }

    private void DoAutoIntrinsic()
    {
        while (paramIntrinsic != -1)
        {
            // Open Intrinsic
            Service.gI().speacialSkill(0);
            Thread.Sleep(500);
            Service.gI().confirmMenu(5, 2);
            Thread.Sleep(500);
            Service.gI().confirmMenu(5, 0);
            Thread.Sleep(500);
        }
    }

    public void CheckAutoIntrinsic(string info)
    {
        if (info.Contains("+"))
        {
            string[] recvInfo = info.Split("+");
            string recvName = recvInfo[0].Trim();
            int recvParam;
            if (int.TryParse(recvInfo[1].Split("%")[0], out recvParam))
            {
                if (curSelectIntrinsic == recvName && recvParam >= paramIntrinsic)
                {
                    GameScr.info1.addInfo("Mở nội tại " + curSelectIntrinsic + " " + paramIntrinsic + "% thành công!", 0);
                    paramIntrinsic = -1;
                    curSelectIntrinsic = "";
                    GameCanvas.menu.menuSelectedItem = GameCanvas.menu.menuItems.size() - 1;
                    GameCanvas.menu.performSelect();
                    GameCanvas.menu.doCloseMenu();
                }
            }
        }
        else if (info.Contains("dưới"))
        {
            string[] recvInfo = info.Split("dưới ");
            string recvName = recvInfo[0].Trim();
            int recvParam;
            if (int.TryParse(recvInfo[1].Split("%")[0], out recvParam))
            {
                if (curSelectIntrinsic == recvName && recvParam >= paramIntrinsic)
                {
                    GameScr.info1.addInfo("Mở nội tại " + curSelectIntrinsic + " " + paramIntrinsic + "% thành công!", 0);
                    paramIntrinsic = -1;
                    curSelectIntrinsic = "";
                    GameCanvas.menu.menuSelectedItem = GameCanvas.menu.menuItems.size() - 1;
                    GameCanvas.menu.performSelect();
                    GameCanvas.menu.doCloseMenu();
                }
            }
        }
        else
        {
            paramIntrinsic = -1;
            curSelectIntrinsic = "";
            GameCanvas.menu.doCloseMenu();
        }
    }

    public void SetIncreasePoint(string strPoint)
    {
        bool success = int.TryParse(strPoint, out int point);
        if (success && indexAutoPoint != -1 && point > 0)
        {
            pointIncrease = point;
            new Thread(new ThreadStart(DoAutoIncreasePoint)).Start();
            GameScr.info1.addInfo("Tự động tăng " + strPointTypes[indexAutoPoint] + " đến " + point, 0);

        }
        else
        {
            GameScr.info1.addInfo("Có lỗi xảy ra (100)", 0);
        }
    }

    private void DoAutoIncreasePoint()
    {
        while (indexAutoPoint != -1 && pointIncrease > 0)
        {
            Char @char = autoPointForPet ? Char.myPetz() : Char.myCharz();
            var currentPoint = indexAutoPoint switch
            {
                0 => @char.cHPGoc,
                1 => @char.cMPGoc,
                2 => @char.cDamGoc,
                3 => @char.cDefGoc,
                4 => @char.cCriticalGoc,
                _ => 0,
            };
            if (currentPoint >= pointIncrease)
            {
                indexAutoPoint = -1;
                pointIncrease = 0;
                GameScr.info1.addInfo("Đã đạt chỉ số yêu cầu", 0);
                break;
            }
            Service.gI().upPotential(autoPointForPet, indexAutoPoint, 100);
            Thread.Sleep(500);
        }
    }

    public void LoadAcc()
    {
        string text = Rms.loadRMSString("accManager");
        if (text == null || text.Trim('|') == string.Empty) return;

        accounts.Clear();
        cmdsChooseAcc.Clear();
        cmdsDelAcc.Clear();

        string[] accs = text.Trim('|').Split('|');
        for (int i = 0; i < accs.Length; i++)
        {
            string[] acc = accs[i].Split('$');

            Account account = new(acc[0], acc[1]);
            accounts.Add(account);

            Command cmd = new(account.getUsername(), this, 102, account);
            cmd.setType();
            cmdsChooseAcc.Add(cmd);

            Command cmdDel = new("Xoá", this, 103, account);
            cmdDel.setTypeDelete();
            cmdsDelAcc.Add(cmdDel);
        }
    }

    public void AddAccount(string user, string pass)
    {
        Account account = new(user, pass);

        int index = accounts.IndexOf(account);
        if (index != -1)
        {
            accounts.RemoveAt(index);
        }
        accounts.Insert(0, account);

        for (int i = 5; i < accounts.Count; i++)
        {
            accounts.RemoveAt(i);
        }
        SaveAcc();
    }

    private void SaveAcc()
    {
        string text = "";
        foreach (Account acc in accounts)
        {
            text += string.Join('$', acc.getUsername(), acc.getPassword());
            text += "|";
        }
        Rms.saveRMSString("accManager", text.Trim('|'));
    }

    //private static Account FindAccWithUsername(string username)
    //{
    //    foreach (Account acc in accounts)
    //    {
    //        if (acc.getUsername().Equals(username))
    //        {
    //            return acc;
    //        }
    //    }

    //    return new Account("", "");
    //}

    private void AutoChat()
    {
        if (string.IsNullOrEmpty(textAutoChat))
        {
            GameScr.info1.addInfo("Chưa cài nội dung tự động chat", 0);
        }
        else
        {
            Service.gI().chat(textAutoChat);
        }
    }

    private void AutoChatTG()
    {
        if (string.IsNullOrEmpty(textAutoChatTG))
        {
            GameScr.info1.addInfo("Chưa cài nội dung tự động chat thế giới", 0);
        }
        else
        {
            Service.gI().chatGlobal(textAutoChatTG);
        }
    }

    public static string EncodeStringToByteArrayString(string inputString, string key)
    {
        byte[] encodedBytes = EncodeToBytes(inputString, key);
        string byteArrayString = BitConverter.ToString(encodedBytes).Replace("-", "");

        return string.Join("-", SplitByLength(byteArrayString, 2));
    }

    static byte[] EncodeToBytes(string inputString, string key)
    {
        byte[] inputBytes = Encoding.UTF8.GetBytes(inputString);
        byte[] keyBytes = Encoding.UTF8.GetBytes(key);
        byte[] encodedBytes = new byte[inputBytes.Length];

        for (int i = 0; i < inputBytes.Length; i++)
        {
            encodedBytes[i] = (byte)(inputBytes[i] ^ keyBytes[i % keyBytes.Length]);
        }

        return encodedBytes;
    }

    static string[] SplitByLength(string str, int length)
    {
        int strLength = str.Length;
        int numSegments = (strLength + length - 1) / length;
        string[] segments = new string[numSegments];

        for (int i = 0; i < numSegments; i++)
        {
            int startIndex = i * length;
            int segmentLength = Math.min(length, strLength - startIndex);
            segments[i] = str.Substring(startIndex, segmentLength);
        }

        return segments;
    }

    public static string DecodeByteArrayString(string byteArrayString, string key)
    {
        try
        {

            string[] hexValues = byteArrayString.Split('-');
            string concatenatedHex = string.Join("", hexValues);
            byte[] encodedBytes = new byte[concatenatedHex.Length / 2];

            for (int i = 0; i < encodedBytes.Length; i++)
            {
                encodedBytes[i] = Convert.ToByte(concatenatedHex.Substring(i * 2, 2), 16);
            }

            string decodedString = DecodeToString(encodedBytes, key);
            return decodedString;
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    static string DecodeToString(byte[] encodedBytes, string key)
    {
        byte[] keyBytes = Encoding.UTF8.GetBytes(key);
        byte[] decodedBytes = new byte[encodedBytes.Length];

        for (int i = 0; i < encodedBytes.Length; i++)
        {
            decodedBytes[i] = (byte)(encodedBytes[i] ^ keyBytes[i % keyBytes.Length]);
        }

        return Encoding.UTF8.GetString(decodedBytes);
    }

    public static void Log(string text)
    {
        if (!isDebugEnable)
        {
            return;
        }
        Debug.Log(text);
    }

    public static void LogSlow(string text, long millis)
    {
        if (!isDebugEnable)
        {
            return;
        }
        if (mSystem.currentTimeMillis() - lastTimeLog > millis)
        {
            lastTimeLog = mSystem.currentTimeMillis();
            Debug.Log(text);
        }
    }

    public static void WriteLog(string message)
    {
        if (!isDebugEnable)
        {
            return;
        }
        try
        {
            string logFileName = "log_" + DateTime.Today.ToString("yyyyMMdd") + "." + "txt";

            FileStream fileStream = new(logFileName, FileMode.OpenOrCreate);
            // 
            StreamWriter streamWriter = new(fileStream);
            streamWriter.WriteLine(DateTime.Today.ToString("HH:mm:ss") + ": " + message);
            streamWriter.Flush();
            streamWriter.Close();
        }
        catch (Exception e)
        {
            Log(e.Message);
        }
    }

    private void LoadSkillToScreen()
    {
        for (int i = 0; i < Char.myCharz().vSkill.size(); i++)
        {
            Skill skill = (Skill)Char.myCharz().vSkill.elementAt(i);

            if (GameCanvas.isTouch && !Main.isPC)
            {
                for (int j = 0; j < GameScr.onScreenSkill.Length; j++)
                {
                    if (GameScr.onScreenSkill[j] == skill)
                    {
                        GameScr.onScreenSkill[j] = null;
                    }
                }
                GameScr.onScreenSkill[i] = skill;
                GameScr.gI().saveonScreenSkillToRMS();
            }
            else
            {
                for (int k = 0; k < GameScr.keySkill.Length; k++)
                {
                    if (GameScr.keySkill[k] == skill)
                    {
                        GameScr.keySkill[k] = null;
                    }
                }
                GameScr.keySkill[i] = skill;
                GameScr.gI().saveKeySkillToRMS();
            }
        }
    }

    public static string DecodeByteArrayString(string byteArrayString)
    {
        try
        {
            string[] hexValues = byteArrayString.Split('-');
            string concatenatedHex = string.Join("", hexValues);
            byte[] encodedBytes = new byte[concatenatedHex.Length / 2];

            for (int i = 0; i < encodedBytes.Length; i++)
            {
                encodedBytes[i] = Convert.ToByte(concatenatedHex.Substring(i * 2, 2), 16);
            }

            string decodedString = DecodeToString(encodedBytes, 69.ToString());
            return decodedString;
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    public static void DoChatGlobal()
    {
        GameCanvas.endDlg();
        if (Char.myCharz().checkLuong() < 5)
        {
            GameCanvas.startOKDlg(mResources.not_enough_luong_world_channel);
            return;
        }
        if (GameCanvas.panel.chatTField == null)
        {
            GameCanvas.panel.chatTField = new ChatTextField();
            GameCanvas.panel.chatTField.tfChat.y = GameCanvas.h - 35 - ChatTextField.gI().tfChat.height;
            GameCanvas.panel.chatTField.initChatTextField();
            GameCanvas.panel.chatTField.parentScreen = GameCanvas.panel;
        }
        GameCanvas.panel.chatTField.strChat = mResources.world_channel_5_luong;
        GameCanvas.panel.chatTField.tfChat.name = mResources.CHAT;
        GameCanvas.panel.chatTField.to = string.Empty;
        GameCanvas.panel.chatTField.isShow = true;
        GameCanvas.panel.chatTField.tfChat.isFocus = true;
        GameCanvas.panel.chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
        if (Main.isWindowsPhone)
        {
            GameCanvas.panel.chatTField.tfChat.strInfo = GameCanvas.panel.chatTField.strChat;
        }
        if (!Main.isPC)
        {
            GameCanvas.panel.chatTField.startChat(GameCanvas.panel, string.Empty);
        }
        else if (GameCanvas.isTouch)
        {
            GameCanvas.panel.chatTField.tfChat.doChangeToTextBox();
        }
    }

    public void GoToBoss(int mapId)
    {
        MyVector myVector = new();
        myVector.addElement(new Command("Đi tới\nMAP " + mapId, this, 1, mapId.ToString()));
        myVector.addElement(new Command("Huỷ", this, 2, null));

        GameCanvas.menu.startAt(myVector, 4);
    }

    public void ChangeFPSTarget()
    {
        Rms.saveRMSInt("isHighFps", isHighFps ? 1 : 0);
        if (isHighFps)
        {
            Application.targetFrameRate = 60;
        }
        else
        {
            Application.targetFrameRate = 30;
        }
    }

    public static Npc GetNpcByTempId(int tempId)
    {
        for (int i = 0; i < GameScr.vNpc.size(); i++)
        {
            Npc npc = (Npc)GameScr.vNpc.elementAt(i);
            if (npc.template.npcTemplateId == tempId)
            {
                return npc;
            }
        }
        return null;
    }

    public static void LoadLogoImages()
    {

       // for (int i = 0; i < 60; i++)
       // {
       //     logos[i] = GameCanvas.LoadImageFromRoot("/logo/" + i + ".png");
       // }

       // //logo = GameCanvas.LoadImageFromRoot("/logo/logo.png");
       // imgBg = GameCanvas.LoadImageFromRoot("/logo/bg.png");
       // imgLogoBig = GameCanvas.LoadImageFromRoot("/logo/logo.png");
       //// imgLogoBig = GameCanvas.LoadImageFromRoot("/logo/logo2.png");
    }

    public static void LoadTickImages()
    {
        for (int i = 0; i < 20; i++)
        {
            ticks[i] = GameCanvas.loadImage("/tick/tick_" + i);
        }
    }

    public static void PaintTicks(mGraphics g, int x, int y)
    {
        int id = GameCanvas.gameTick / 4 % 20;
        if (ticks[id] != null)
        {
            g.drawImage(ticks[id], x, y);
        }
    }

    private static IEnumerator LoadFile(string fullPath)
    {
        string fileUri = "file://" + fullPath;

        using UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(fileUri, AudioType.OGGVORBIS);
        www.certificateHandler = new BypassCertificateHandler();

        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(www.error);
        }
        else
        {
            AudioClip temp = DownloadHandlerAudioClip.GetContent(www);
            musics.Add(temp);
        }
    }

    public static void InitMusic()
    {
        int fromRms = Rms.loadRMSInt("musicSize");
        musicCount = (fromRms == -1 ? 0 : fromRms);
        for (int i = 0; i < musicCount; i++)
        {
            string fullPath = Rms.GetiPhoneDocumentsPath() + "/music_" + i + ".ogg";
            if (File.Exists(fullPath))
            {
                CoroutineRunner.Instance.RunCoroutine(LoadFile(fullPath));
            }
            else
            {
                Debug.LogWarning("File does not exist: " + fullPath);
            }
        }
    }

    #region Auto Bo Mong
    public static bool isAutoBoMong = false;
    public static int autoBoMongTaskType = 0; // 0: Nhiệm vụ hàng ngày, 1: Nhiệm vụ tu luyện
    public static int autoBoMongLevel = 1;    // Level 1 -> 5 (Dành cho Nhiệm vụ tu luyện)
    private static Thread threadAutoBoMong = null;

    // Parsed task state directly from Bò Mộng dialog / notifications
    public static bool boMongHasTask = false;
    public static bool boMongIsDone = false;
    public static string boMongMobName = "";
    public static int boMongTargetMapId = -1;
    public static int boMongCount = 0;
    public static int boMongMaxCount = 0;
    public static int boMongPercent = 0;

    public static void ResetBoMongTask()
    {
        boMongHasTask = false;
        boMongIsDone = false;
        boMongMobName = "";
        boMongTargetMapId = -1;
        boMongCount = 0;
        boMongMaxCount = 0;
        boMongPercent = 0;
        TaskOrder curTask = GetCurrentBoMongTask();
        if (curTask != null)
        {
            Char.myCharz().taskOrders.removeElement(curTask);
        }
    }

    public static bool HasBoMongTask()
    {
        if (boMongHasTask && !string.IsNullOrEmpty(boMongMobName)) return true;
        return GetCurrentBoMongTask() != null;
    }

    public static bool IsBoMongTaskDone()
    {
        if (boMongIsDone || boMongPercent >= 100 || (boMongMaxCount > 0 && boMongCount >= boMongMaxCount))
        {
            return true;
        }
        TaskOrder curTask = GetCurrentBoMongTask();
        if (curTask != null && curTask.count >= curTask.maxCount)
        {
            return true;
        }
        return false;
    }

    public static void OnServerAddInfo(string s)
    {
        if (!isAutoBoMong || string.IsNullOrEmpty(s)) return;
        string sLower = s.ToLower();

        if (sLower.Contains("100%") || sLower.Contains("hoàn thành nhiệm vụ") || sLower.Contains("đã hoàn thành: 100%"))
        {
            boMongPercent = 100;
            boMongIsDone = true;
            GameScr.info1.addInfo("Nhiệm vụ Bò Mộng đạt 100%!", 0);
            return;
        }

        if (boMongHasTask)
        {
            int pOpen = s.IndexOf('(');
            int pClose = s.IndexOf('%');
            if (pOpen >= 0 && pClose > pOpen)
            {
                string pStr = s.Substring(pOpen + 1, pClose - pOpen - 1).Trim();
                if (int.TryParse(pStr, out int pct))
                {
                    boMongPercent = pct;
                    if (boMongPercent >= 100)
                    {
                        boMongIsDone = true;
                    }
                }
            }

            if (s.Contains("/"))
            {
                int slash = s.IndexOf('/');
                string before = s.Substring(0, slash);
                string after = s.Substring(slash + 1);
                string[] bParts = before.Split(' ');
                string[] aParts = after.Split(' ', '(', '%', ')');
                if (int.TryParse(bParts[bParts.Length - 1].Trim(), out int curC) && int.TryParse(aParts[0].Trim(), out int maxC))
                {
                    boMongCount = curC;
                    boMongMaxCount = maxC;
                    if (boMongMaxCount > 0)
                    {
                        boMongPercent = (boMongCount * 100) / boMongMaxCount;
                    }
                    if (boMongCount >= boMongMaxCount || boMongPercent >= 100)
                    {
                        boMongIsDone = true;
                    }
                }
            }
        }
    }

    public static void ParseBoMongChat(string chat)
    {
        if (string.IsNullOrEmpty(chat)) return;

        try
        {
            if (chat.Contains("Nhiệm vụ hiện tại:") || chat.Contains("hoàn thành:"))
            {
                boMongHasTask = true;

                int idxTieuDiet = chat.IndexOf("Tiêu diệt ", StringComparison.OrdinalIgnoreCase);
                if (idxTieuDiet >= 0)
                {
                    string after = chat.Substring(idxTieuDiet + 10).Trim();
                    string targetLine = after.Split('\n')[0].Trim();
                    
                    int parenIdx = targetLine.IndexOf('(');
                    if (parenIdx >= 0)
                    {
                        targetLine = targetLine.Substring(0, parenIdx).Trim();
                    }

                    string[] parts = targetLine.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2 && int.TryParse(parts[0], out int maxC))
                    {
                        boMongMaxCount = maxC;
                        boMongMobName = string.Join(" ", parts, 1, parts.Length - 1).Trim();
                    }
                    else if (parts.Length >= 1)
                    {
                        boMongMobName = targetLine;
                    }
                }

                int idxHoanThanh = chat.IndexOf("hoàn thành:", StringComparison.OrdinalIgnoreCase);
                if (idxHoanThanh >= 0)
                {
                    string progLine = chat.Substring(idxHoanThanh + 11).Trim().Split('\n')[0].Trim();
                    if (progLine.Contains("/"))
                    {
                        string[] numParts = progLine.Split('/')[0].Trim().Split(' ');
                        string curStr = numParts[numParts.Length - 1].Trim();
                        if (int.TryParse(curStr, out int curC))
                        {
                            boMongCount = curC;
                        }

                        string afterSlash = progLine.Substring(progLine.IndexOf('/') + 1).Trim();
                        string maxStr = afterSlash.Split(' ')[0].Trim();
                        if (int.TryParse(maxStr, out int maxC2))
                        {
                            boMongMaxCount = maxC2;
                        }
                    }

                    int pOpen = progLine.IndexOf('(');
                    int pClose = progLine.IndexOf('%');
                    if (pOpen >= 0 && pClose > pOpen)
                    {
                        string pStr = progLine.Substring(pOpen + 1, pClose - pOpen - 1).Trim();
                        if (int.TryParse(pStr, out int pct))
                        {
                            boMongPercent = pct;
                        }
                    }
                }

                if (boMongPercent >= 100 || (boMongMaxCount > 0 && boMongCount >= boMongMaxCount))
                {
                    boMongIsDone = true;
                }
                else
                {
                    boMongIsDone = false;
                }

                boMongTargetMapId = FindMapForMob(boMongMobName);

                GameScr.info1.addInfo("Bò Mộng: " + boMongMobName + " (" + boMongCount + "/" + boMongMaxCount + " - " + boMongPercent + "%)", 0);
            }
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
        }
    }

    public static void ToggleAutoBoMong()
    {
        isAutoBoMong = !isAutoBoMong;
        if (isAutoBoMong)
        {
            GameScr.info1.addInfo("Auto Bò Mộng: BẬT", 0);
            if (threadAutoBoMong == null || !threadAutoBoMong.IsAlive)
            {
                threadAutoBoMong = new Thread(AutoBoMongLoop);
                threadAutoBoMong.IsBackground = true;
                threadAutoBoMong.Start();
            }
        }
        else
        {
            GameScr.info1.addInfo("Auto Bò Mộng: TẮT", 0);
            PickMob.tanSat = false;
            GI().autoAttack = false;
        }
    }

    public static void HandleNpcMenu(int npcId, string[] menu, string chat = null)
    {
        if (npcId != 17 || !isAutoBoMong || menu == null || menu.Length == 0) return;

        if (!string.IsNullOrEmpty(chat))
        {
            ParseBoMongChat(chat);
        }

        // If we already have an active quest and it is NOT done, close menu so AutoBoMongLoop can teleport to quest map!
        if (boMongHasTask && !boMongIsDone && !IsBoMongTaskDone())
        {
            if (GameCanvas.menu != null && GameCanvas.menu.showMenu)
            {
                GameCanvas.menu.doCloseMenu();
            }
            return;
        }

        bool isCompleted = boMongIsDone || IsBoMongTaskDone();

        // 1. Nhận thưởng / Báo cáo / Hoàn thành nhiệm vụ
        for (sbyte i = 0; i < menu.Length; i++)
        {
            if (string.IsNullOrEmpty(menu[i])) continue;
            string opt = menu[i].Trim().ToLower();
            if (opt.Contains("nhận thưởng") || opt.Contains("báo cáo") || opt.Contains("trả nhiệm vụ") || opt.Contains("hoàn thành"))
            {
                Service.gI().confirmMenu(17, i);
                GameScr.info1.addInfo("Đã nhận thưởng nhiệm vụ Bò Mộng!", 0);
                ResetBoMongTask();
                if (GameCanvas.menu != null && GameCanvas.menu.showMenu)
                {
                    GameCanvas.menu.doCloseMenu();
                }
                return;
            }
        }

        // 2. Chọn cấp độ rèn luyện (Level 1, Level 2, Level 3, Level 4, Level 5)
        bool hasLevel = false;
        for (int i = 0; i < menu.Length; i++)
        {
            if (!string.IsNullOrEmpty(menu[i]) && menu[i].ToLower().Contains("level"))
            {
                hasLevel = true;
                break;
            }
        }

        if (hasLevel)
        {
            string targetLevel = "level " + autoBoMongLevel;
            sbyte targetIndex = -1;
            for (sbyte i = 0; i < menu.Length; i++)
            {
                if (!string.IsNullOrEmpty(menu[i]) && menu[i].ToLower().Trim().Contains(targetLevel))
                {
                    targetIndex = i;
                    break;
                }
            }

            if (targetIndex == -1)
            {
                int idx = autoBoMongLevel - 1;
                if (idx >= 0 && idx < menu.Length && !menu[idx].ToLower().Contains("từ chối"))
                {
                    targetIndex = (sbyte)idx;
                }
            }

            if (targetIndex != -1)
            {
                Service.gI().confirmMenu(17, targetIndex);
                GameScr.info1.addInfo("Đã chọn Tu luyện: Level " + autoBoMongLevel, 0);
                return;
            }
        }

        // 3. Xác nhận / Đồng ý nhận nhiệm vụ
        for (sbyte i = 0; i < menu.Length; i++)
        {
            if (string.IsNullOrEmpty(menu[i])) continue;
            string opt = menu[i].Trim().ToLower();
            if (opt.Contains("nhận nhiệm vụ") || opt.Contains("đồng ý") || opt.Contains("nhận lời") || opt == "ok" || opt == "có")
            {
                Service.gI().confirmMenu(17, i);
                GameScr.info1.addInfo("Đã nhận nhiệm vụ Bò Mộng!", 0);
                if (GameCanvas.menu != null && GameCanvas.menu.showMenu)
                {
                    GameCanvas.menu.doCloseMenu();
                }
                return;
            }
        }

        // 4. Menu chính Bò Mộng: ["Nhiệm vụ hàng ngày", "Nhiệm vụ tu luyện", "Từ chối"]
        for (sbyte i = 0; i < menu.Length; i++)
        {
            if (string.IsNullOrEmpty(menu[i])) continue;
            string opt = menu[i].Trim().ToLower();

            int typeToSelect = autoBoMongTaskType;
            if (isCompleted)
            {
                TaskOrder curTask = GetCurrentBoMongTask();
                if (curTask != null)
                {
                    typeToSelect = (curTask.taskId == 0) ? 0 : 1;
                }
            }

            if (typeToSelect == 0 && opt.Contains("hàng ngày"))
            {
                Service.gI().confirmMenu(17, i);
                return;
            }
            if (typeToSelect == 1 && opt.Contains("tu luyện"))
            {
                Service.gI().confirmMenu(17, i);
                return;
            }
        }
    }

    public static TaskOrder GetCurrentBoMongTask()
    {
        if (Char.myCharz().taskOrders == null || Char.myCharz().taskOrders.size() == 0)
        {
            return null;
        }
        for (int i = 0; i < Char.myCharz().taskOrders.size(); i++)
        {
            TaskOrder task = (TaskOrder)Char.myCharz().taskOrders.elementAt(i);
            if (task == null) continue;
            if (autoBoMongTaskType == 0 && task.taskId == 0)
            {
                return task;
            }
            if (autoBoMongTaskType == 1 && task.taskId != 0)
            {
                return task;
            }
        }
        return null;
    }

    public static int GetMobTemplateIdByName(string mobName)
    {
        if (string.IsNullOrEmpty(mobName) || Mob.arrMobTemplate == null) return -1;
        string clean = mobName.Trim().ToLower();
        for (int i = 0; i < Mob.arrMobTemplate.Length; i++)
        {
            if (Mob.arrMobTemplate[i] != null && !string.IsNullOrEmpty(Mob.arrMobTemplate[i].name))
            {
                string tName = Mob.arrMobTemplate[i].name.Trim().ToLower();
                if (tName == clean || tName.Contains(clean) || clean.Contains(tName))
                {
                    return i;
                }
            }
        }
        return -1;
    }

    public static int FindMapForMob(string mobName)
    {
        if (string.IsNullOrEmpty(mobName)) return -1;
        string nameLower = mobName.ToLower().Trim();

        // 1. If current map already has this mob, stay here!
        for (int i = 0; i < GameScr.vMob.size(); i++)
        {
            Mob m = (Mob)GameScr.vMob.elementAt(i);
            if (m != null && m.getTemplate() != null)
            {
                if (m.getTemplate().name.ToLower().Contains(nameLower) || nameLower.Contains(m.getTemplate().name.ToLower()))
                {
                    return TileMap.mapID;
                }
            }
        }

        // 2. Check if any map name contains the mob name
        if (XmapController.mapNames != null)
        {
            for (int i = 0; i < XmapController.mapNames.Length; i++)
            {
                string mName = XmapController.mapNames[i];
                if (!string.IsNullOrEmpty(mName) && mName.ToLower().Contains(nameLower))
                {
                    return i;
                }
            }
        }

        // 3. Known special mob names in NRO
        if (nameLower.Contains("nappa")) return 68;
        if (nameLower.Contains("appule")) return 70;
        if (nameLower.Contains("raspberry")) return 71;
        if (nameLower.Contains("kuku")) return 68;
        if (nameLower.Contains("mập đầu đinh")) return 64;
        if (nameLower.Contains("rambo")) return 66;
        if (nameLower.Contains("thằn lằn bay") || nameLower.Contains("than lan bay")) return 4;
        if (nameLower.Contains("phi long")) return 3;
        if (nameLower.Contains("quỷ bay") || nameLower.Contains("quy bay")) return 11;
        if (nameLower.Contains("heo rừng") || nameLower.Contains("heo rung")) return 18;
        if (nameLower.Contains("mộc nhân") || nameLower.Contains("moc nhan")) return (Char.myCharz().cgender == 0) ? 0 : ((Char.myCharz().cgender == 1) ? 7 : 14);
        if (nameLower.Contains("khủng long") || nameLower.Contains("khung long")) return 1;
        if (nameLower.Contains("quỷ đất") || nameLower.Contains("quy dat")) return 8;
        if (nameLower.Contains("quái mẹ") || nameLower.Contains("quai me")) return 15;
        if (nameLower.Contains("thằn lằn") || nameLower.Contains("than lan")) return 2;
        if (nameLower.Contains("chó rừng") || nameLower.Contains("cho rung")) return 16;
        if (nameLower.Contains("ốc sên") || nameLower.Contains("oc sen")) return 9;
        if (nameLower.Contains("heo mọi") || nameLower.Contains("heo moi")) return 17;
        if (nameLower.Contains("chuồn chuồn") || nameLower.Contains("chuon chuon")) return 11;
        if (nameLower.Contains("bạch tuộc") || nameLower.Contains("bach tuoc")) return 31;
        if (nameLower.Contains("tôm") || nameLower.Contains("tom")) return 33;
        if (nameLower.Contains("xên") || nameLower.Contains("xen")) return 100;
        if (nameLower.Contains("cooler")) return 108;
        if (nameLower.Contains("burter") || nameLower.Contains("raiti") || nameLower.Contains("ginyu")) return 79;
        if (nameLower.Contains("tai đỏ") || nameLower.Contains("tai do")) return 92;
        if (nameLower.Contains("búp bê") || nameLower.Contains("bup be")) return 93;
        if (nameLower.Contains("đầu búa") || nameLower.Contains("dau bua")) return 94;

        // 4. Try matching mob template ID and using GetMapByMobId
        int tmplId = GetMobTemplateIdByName(mobName);
        if (tmplId >= 0)
        {
            int mapId = GetMapByMobId(tmplId);
            if (mapId >= 0) return mapId;
        }

        return -1;
    }

    public static int GetTaskMapId(TaskOrder task)
    {
        if (task == null) return -1;

        for (int i = 0; i < GameScr.vMob.size(); i++)
        {
            Mob mob = (Mob)GameScr.vMob.elementAt(i);
            if (mob != null && mob.templateId == task.killId)
            {
                return TileMap.mapID;
            }
        }

        if (!string.IsNullOrEmpty(task.description) && XmapController.mapNames != null)
        {
            int bestMapId = -1;
            int bestLen = 0;
            for (int i = 0; i < XmapController.mapNames.Length; i++)
            {
                string mName = XmapController.mapNames[i];
                if (!string.IsNullOrEmpty(mName) && mName.Length > 2 &&
                    task.description.IndexOf(mName, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (mName.Length > bestLen)
                    {
                        bestLen = mName.Length;
                        bestMapId = i;
                    }
                }
            }
            if (bestMapId != -1) return bestMapId;
        }

        if (task.mapId > 0 && XmapController.mapNames != null && task.mapId < XmapController.mapNames.Length)
        {
            return task.mapId;
        }

        int mobMap = GetMapByMobId(task.killId);
        if (mobMap != -1) return mobMap;

        if (task.mapId == 0) return 0;

        return -1;
    }

    public static int GetMapByMobId(int mobTemplateId)
    {
        switch (mobTemplateId)
        {
            case 0: return 1;
            case 1: return 1;
            case 2: return 8;
            case 3: return 15;
            case 4: return 2;
            case 5: return 9;
            case 6: return 16;
            case 7: return 3;
            case 8: return 11;
            case 9: return 17;
            case 10: return 4;
            case 11: return 12;
            case 12: return 18;
            case 13: return 27;
            case 14: return 28;
            case 15: return 29;
            case 16: return 30;
            case 17: return 6;
            case 18: return 7;
            case 19: return 2;
            case 20: return 9;
            case 21: return 16;
            case 22: return 4;
            case 23: return 12;
            case 24: return 18;
            case 25: return 3;
            case 26: return 11;
            case 27: return 17;
            case 28: return 2;
            case 29: return 9;
            case 30: return 16;
            default: return 1;
        }
    }

    public static string GetMapNameById(int mapId)
    {
        if (XmapController.mapNames != null && mapId >= 0 && mapId < XmapController.mapNames.Length && !string.IsNullOrEmpty(XmapController.mapNames[mapId]))
        {
            return XmapController.mapNames[mapId];
        }
        return "Map " + mapId;
    }

    private static void GoToBoMongAndInteract(bool isReport)
    {
        const int MAP_BO_MONG = 47;
        const int NPC_BO_MONG = 17;

        if (TileMap.mapID != MAP_BO_MONG)
        {
            GameScr.info1.addInfo(isReport ? "Đang về Rừng Karin báo cáo..." : "Đang đến Rừng Karin nhận NV...", 0);
            XmapController.StartRunToMapId(MAP_BO_MONG);
            while (TileMap.mapID != MAP_BO_MONG && isAutoBoMong)
            {
                if (Char.myCharz().cHP <= 0 || Char.myCharz().statusMe == 14)
                {
                    Service.gI().returnTownFromDead();
                    Thread.Sleep(3000);
                    XmapController.StartRunToMapId(MAP_BO_MONG);
                }
                Thread.Sleep(500);
            }
            if (!isAutoBoMong) return;
            Thread.Sleep(1000);
        }

        if (TileMap.mapID != MAP_BO_MONG) return;

        GI().GotoNpc(NPC_BO_MONG);
        if (Math.abs(Char.myCharz().cx - 614) > 50)
        {
            GI().MoveTo(614, 336);
        }
        Thread.Sleep(600);

        for (int i = 0; i < GameScr.vNpc.size(); i++)
        {
            Npc npc = (Npc)GameScr.vNpc.elementAt(i);
            if (npc != null && npc.template.npcTemplateId == NPC_BO_MONG)
            {
                Char.myCharz().npcFocus = npc;
                break;
            }
        }

        Service.gI().openMenu(NPC_BO_MONG);

        for (int wait = 0; wait < 15 && isAutoBoMong; wait++)
        {
            Thread.Sleep(200);
            if (isReport)
            {
                if (!IsBoMongTaskDone()) break;
            }
            else
            {
                if (HasBoMongTask()) break;
            }
        }

        if (GameCanvas.menu != null && GameCanvas.menu.showMenu)
        {
            GameCanvas.menu.doCloseMenu();
        }
    }

    private static void AutoBoMongLoop()
    {
        while (isAutoBoMong)
        {
            try
            {
                if (Char.myCharz().cHP > 0 && Char.myCharz().cHP < Char.myCharz().cHPFull * 30 / 100)
                {
                    GameScr.gI().doUseHP();
                }

                if (Char.myCharz().cHP <= 0 || Char.myCharz().statusMe == 14)
                {
                    GameScr.info1.addInfo("Nhân vật bị hạ, đang hồi sinh...", 0);
                    Service.gI().returnTownFromDead();
                    Thread.Sleep(3000);
                    continue;
                }

                // 1. If completed (100%), return to Karin to turn in
                if (IsBoMongTaskDone())
                {
                    PickMob.tanSat = false;
                    GI().autoAttack = false;

                    GameScr.info1.addInfo("Nhiệm vụ Bò Mộng hoàn thành (100%)! Đang quay về báo cáo...", 0);
                    GoToBoMongAndInteract(isReport: true);
                    Thread.Sleep(1500);

                    if (IsBoMongTaskDone())
                    {
                        ResetBoMongTask();
                    }
                    Thread.Sleep(1000);
                    continue;
                }

                // 2. If no task accepted, go to Karin and interact to accept
                if (!HasBoMongTask())
                {
                    GoToBoMongAndInteract(isReport: false);
                    Thread.Sleep(2000);
                    continue;
                }

                // 3. Resolve target map
                int targetMapId = boMongTargetMapId;
                if (targetMapId < 0)
                {
                    targetMapId = FindMapForMob(boMongMobName);
                }
                if (targetMapId < 0)
                {
                    TaskOrder t = GetCurrentBoMongTask();
                    if (t != null) targetMapId = GetTaskMapId(t);
                }

                if (targetMapId < 0)
                {
                    GameScr.info1.addInfo("Không xác định được map cho quái: " + boMongMobName, 0);
                    Thread.Sleep(5000);
                    continue;
                }

                // 4. Travel to target map via Xmap
                if (TileMap.mapID != targetMapId)
                {
                    PickMob.tanSat = false;
                    GI().autoAttack = false;

                    GameScr.info1.addInfo("Đang đến " + GetMapNameById(targetMapId) + " (" + targetMapId + ") tiêu diệt " + boMongMobName + "...", 0);
                    XmapController.StartRunToMapId(targetMapId);
                    while (TileMap.mapID != targetMapId && isAutoBoMong)
                    {
                        if (Char.myCharz().cHP <= 0 || Char.myCharz().statusMe == 14)
                        {
                            Service.gI().returnTownFromDead();
                            Thread.Sleep(3000);
                            XmapController.StartRunToMapId(targetMapId);
                        }
                        Thread.Sleep(500);
                    }
                    if (!isAutoBoMong) break;
                    Thread.Sleep(1000);
                }

                // 5. Hunt the mob at target map
                if (TileMap.mapID == targetMapId)
                {
                    int targetMobTmplId = GetMobTemplateIdByName(boMongMobName);
                    if (targetMobTmplId < 0)
                    {
                        for (int i = 0; i < GameScr.vMob.size(); i++)
                        {
                            Mob m = (Mob)GameScr.vMob.elementAt(i);
                            if (m != null && m.getTemplate() != null)
                            {
                                if (m.getTemplate().name.ToLower().Contains(boMongMobName.ToLower()) ||
                                    boMongMobName.ToLower().Contains(m.getTemplate().name.ToLower()))
                                {
                                    targetMobTmplId = m.templateId;
                                    break;
                                }
                            }
                        }
                    }

                    if (targetMobTmplId >= 0)
                    {
                        if (!PickMob.TypeMobsTanSat.Contains(targetMobTmplId))
                        {
                            PickMob.TypeMobsTanSat.Clear();
                            PickMob.TypeMobsTanSat.Add(targetMobTmplId);
                        }
                    }
                    else
                    {
                        PickMob.TypeMobsTanSat.Clear();
                    }

                    PickMob.tanSat = true;
                    GI().autoAttack = true;

                    int lastCount = boMongCount;
                    int lastPct = boMongPercent;

                    while (isAutoBoMong && TileMap.mapID == targetMapId)
                    {
                        if (Char.myCharz().cHP > 0 && Char.myCharz().cHP < Char.myCharz().cHPFull * 30 / 100)
                        {
                            GameScr.gI().doUseHP();
                        }

                        if (Char.myCharz().cHP <= 0 || Char.myCharz().statusMe == 14)
                        {
                            Service.gI().returnTownFromDead();
                            Thread.Sleep(3000);
                            break;
                        }

                        if (IsBoMongTaskDone())
                        {
                            break;
                        }

                        TaskOrder t = GetCurrentBoMongTask();
                        if (t != null)
                        {
                            boMongCount = t.count;
                            boMongMaxCount = t.maxCount;
                            if (t.count >= t.maxCount)
                            {
                                boMongIsDone = true;
                                break;
                            }
                        }

                        if (boMongCount != lastCount || boMongPercent != lastPct)
                        {
                            lastCount = boMongCount;
                            lastPct = boMongPercent;
                            GameScr.info1.addInfo("Bò Mộng: " + boMongMobName + " (" + boMongCount + "/" + boMongMaxCount + " - " + boMongPercent + "%)", 0);
                        }

                        Thread.Sleep(800);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                Thread.Sleep(1000);
            }
        }

        PickMob.tanSat = false;
        GI().autoAttack = false;
    }
    #endregion
}