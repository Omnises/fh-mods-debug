using Fahrenheit.Core;
using Fahrenheit.Core.Atel;
using Fahrenheit.Core.FFX;
using Fahrenheit.Core.FFX.Battle;
using Fahrenheit.Core.FFX.Ids;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using static Fahrenheit.Core.FFX.Globals;
using Fahrenheit.Mods.Debug.GUI;

namespace Fahrenheit.Mods.Debug;

public unsafe partial class DebugModule
{
    public static int* takara_pointer => FhUtil.ptr_at<int>(0xD35FEC);
    public static int* buki_get_pointer => FhUtil.ptr_at<int>(0xD35FF4);


    // AtelEventSetUp
    private static FhMethodHandle<AtelEventSetUp> _AtelEventSetUp;

    public static char* get_event_name(uint event_id) => FhUtil.get_fptr<AtelGetEventName>(0x4796e0)(event_id);
    public static int atel_stack_pop(int* param_1, AtelStack* atelStack) => FhUtil.get_fptr<AtelStackPop>(0x0046de90)(param_1, atelStack);

    private static FhMethodHandle<Common_obtainTreasureInit> _Common_obtainTreasureInit;
    private static FhMethodHandle<Common_obtainTreasureSilentlyInit> _Common_obtainTreasureSilentlyInit;
    private static FhMethodHandle<CT_RetInt_01B6> _Common_isBrotherhoodUnpoweredRetInt;
    private static FhMethodHandle<Common_upgradeBrotherhoodRetInt> _Common_upgradeBrotherhoodRetInt;
    private static FhMethodHandle<Common_obtainBrotherhoodRetInt> _Common_obtainBrotherhoodRetInt;
    //private static FhMethodHandle<Common_grantCelestialUpgrade> _Common_grantCelestialUpgrade;
    private static FhMethodHandle<Common_setPrimerCollected> _Common_setPrimerCollected;
    private static FhMethodHandle<Common_transitionToMap> _Common_transitionToMap;
    private static FhMethodHandle<Common_warpToMap> _Common_warpToMap;

    private static FhMethodHandle<TkSetLegendAbility> _TkSetLegendAbility;

    private static FhMethodHandle<SgEvent_showModularMenuInit> _SgEvent_showModularMenuInit;

    //private static FhMethodHandle<Common_playFieldVoiceLineInit> _Common_playFieldVoiceLineInit;
    //private static FhMethodHandle<Common_playFieldVoiceLineExec> _Common_playFieldVoiceLineExec;
    //private static FhMethodHandle<Common_playFieldVoiceLineResultInt> _Common_playFieldVoiceLineResultInt;



    private static Common_playFieldVoiceLineInit _Common_playFieldVoiceLineInit;
    private static Common_playFieldVoiceLineExec _Common_playFieldVoiceLineExec;
    private static Common_playFieldVoiceLineResultInt _Common_playFieldVoiceLineResultInt;

    private static Common_00D6Init _Common_00D6Init;
    private static Common_00D6Exec _Common_00D6Exec;
    private static Common_00D6ResultInt _Common_00D6ResultInt;


    // Common.01D1Init
    private static Common_01D1Init _Common_01D1Init;
    // Common.01D1Exec
    private static Common_01D1Exec _Common_01D1Exec;

    private static FhMethodHandle<Common_addPartyMember> _Common_addPartyMember;
    private static FhMethodHandle<Common_removePartyMember> _Common_removePartyMember;
    private static FhMethodHandle<Common_removePartyMemberLongTerm> _Common_removePartyMemberLongTerm;
    private static FhMethodHandle<Common_setWeaponInvisible> _Common_setWeaponVisibilty;
    private static FhMethodHandle<Common_putPartyMemberInSlot> _Common_putPartyMemberInSlot;

    private static FhMethodHandle<Common_pushParty> _Common_pushParty;
    private static FhMethodHandle<Common_popParty> _Common_popParty;

    // getCurrentPartySlots
    private static FhMethodHandle<MsGetSavePartyMember> _MsGetSavePartyMember;

    // Battle releated
    private static MsBtlListGroup _MsBtlListGroup;
    private static FhMethodHandle<MsBattleExe> _MsBattleExe;
    private static FhMethodHandle<MsMonsterCapture> _MsMonsterCapture;
    private static FhMethodHandle<MsCalcCommand> _MsCalcCommand;
    private static FhMethodHandle<MsDamageCheckDeath> _MsDamageCheckDeath;
    public static MsBattleLabelExe _MsBattleLabelExe;
    private static FhMethodHandle<FUN_00791820> _FUN_00791820;
    public static FhMethodHandle<FUN_00783bb0> _FUN_00783bb0;
    public static MsGetMon _MsGetMon;

    private static MsGetCommand _MsGetCommand;
    private static FUN_0078d100 _FUN_0078d100;
    private static FUN_0078bb30 _FUN_0078bb30;

    private static FhMethodHandle<MsBtlGetPos> _MsBtlGetPos;

    private static FhMethodHandle<MsBtlReadSetScene> _MsBtlReadSetScene;

    // giveItem
    private static FhMethodHandle<FUN_007905a0> _FUN_007905a0;
    // giveKeyItem
    // takeGil


    // readFromBin
    private static FhMethodHandle<FUN_007ab890> _FUN_007ab890;

    // getWeaponName
    private static FhMethodHandle<FUN_007a0d10> _FUN_007a0d10;
    // getWeaponModel
    private static FhMethodHandle<FUN_007a0c70> _FUN_007a0c70;
    // obtainTreasureCleanup
    private static FhMethodHandle<FUN_007993f0> _FUN_007993f0;

    private static MsGetChr _MsGetChr;
    private static FhCall.MsGetComData _MsGetComData;
    private static FhCall.MsGetCommandUse _MsGetCommandUse;
    private static FhCall.MsGetCommandMP _MsGetCommandMP;
    private static FhCall.MsGetRamChrMonster _MsGetRamChrMonster;
    private static FhCall.TODrawCrossBoxXYWHC2 _TODrawCrossBoxXYWHC2;


    private static FhMethodHandle<TkMenuAppearMainCmdWindow> _TkMenuAppearMainCmdWindow;

    // Sphere Grid Experiment
    private static FhMethodHandle<eiAbmParaGet> _eiAbmParaGet;
    private static FhMethodHandle<MsSetSaveParam> _MsSetSaveParam;
    private static FhMethodHandle<MsSetRamChrParam> _MsSetRamChrParam;
    private static FhMethodHandle<FUN_00a48910> _FUN_00a48910;

    private static FhMethodHandle<MsApUp> _MsApUp;


    private static FhMethodHandle<openFile> _openFile;
    private static readFile _readFile;
    private static FhMethodHandle<FUN_0070aec0> _FUN_0070aec0;

    private static FhCall.ChN_ReadSystemMGRP _ChN_ReadSystemMGRP;
    private static Common_loadModel _Common_loadModel;
    private static Common_0043 _Common_0043;
    private static Common_linkFieldToBattleActor _Common_linkFieldToBattleActor;
    private static FhCall.SndSepPlay _SndSepPlay;


    public static MsGetExcelData _MsGetExcelData;

    private static FhMethodHandle<Map_800F> _Map_800F;

    private static FhMethodHandle<FUN_0086bec0> _FUN_0086bec0;
    private static FhMethodHandle<FUN_0086bea0> _FUN_0086bea0;

    private static FhMethodHandle<graphicInitFMVPlayer> _graphicInitFMVPlayer;

    private static FhMethodHandle<FUN_00656c90> _FUN_00656c90;
    private static FUN_0065ee30 _FUN_0065ee30;
    private static ClusterManager_loadPCluster _ClusterManager_loadPCluster;
    private static Phyre_PFramework_PApplication_FixupClusters _Phyre_PFramework_PApplication_FixupClusters;
    private static ClusterManager_releasePCluster _ClusterManager_releasePCluster;
    private static ClusterManager_getPClusterByName _ClusterManager_getPClusterByName;
    private static fiosUnifyFilename _fiosUnifyFilename;


    // ObtainTreasure related
    private static FhMethodHandle<TkMsImportantSet> _TkMsImportantSet;
    private static MsPayGIL _MsPayGIL;
    private static SndSepPlaySimple _SndSepPlaySimple;
    private static MsGetSaveWeapon _MsGetSaveWeapon;
    private static FUN_007ab930 _FUN_007ab930; // giveWeapon?
    private static AtelGetCurCtrlWork _AtelGetCurCtrlWork;
    private static MsFieldItemGet _MsFieldItemGet;
    private static TkMsGetRomItem _TkMsGetRomItem;
    private static MsSaveItemUse _MsSaveItemUse;
    private static MsImportantName _MsImportantName;
    private static CT_RetInt_0065 _CT_RetInt_0065;
    private static CT_RetInt_006A _CT_RetInt_006A;
    private static FhCall.MsBtlGetInit _MsBtlGetInit;
    private static AtelGetMesWinWork _AtelGetMesWinWork;
    private static FUN_008b8910 _FUN_008b8910; // setMessageWindowVariableType? (0: text*, 1: int)
    private static FUN_008bda20 _FUN_008bda20; // getMenuText
    private static FUN_008b8930 _FUN_008b8930; // setMessageWindowVariable
    private static FUN_0086a0c0 _FUN_0086a0c0;


    // Voice related
    private static FhMethodHandle<FmodVoice_dataChange> _FmodVoice_dataChange;
    private static FMOD_EventSystem_load _FMOD_EventSystem_load;

    private static FhMethodHandle<FfxFmod_soundInit_setLang> _FfxFmod_soundInit_setLang;
    private static FhMethodHandle<LocalizationManager_Initialize> _LocalizationManager_Initialize;
    public static LocalizationManager_GetInstance _LocalizationManager_GetInstance;
    public static FfxFmod_soundInit _FfxFmod_soundInit;
    public static FmodVoice_initList _FmodVoice_initList;


    // Custom namespace
    private static FhMethodHandle<AtelInitTotal> _AtelInitTotal;
    public static void AtelSetUpCallFunc(int id, nint nameSpacePtr) => FhUtil.get_fptr<AtelSetUpCallFunc>(__addr_AtelSetUpCallFunc)(id, nameSpacePtr);

    // Airship menu related
    public static FUN_00867370 _FUN_00867370;
    public static FUN_008671d0 _FUN_008671d0;
    public static Map_show2DLayerResultInt _Map_show2DLayerResultInt;
    public static Map_hide2DLayerResultInt _Map_hide2DLayerResultInt;

    // Drawing
    public static TOMkpCrossExtMesFontLClutTypeRGBA _TOMkpCrossExtMesFontLClutTypeRGBA;
    public static ToMakeBtlEasyFont _ToMakeBtlEasyFont;

    public void init_hooks()
    {
        const string game = "FFX.exe";

        _AtelEventSetUp = new FhMethodHandle<AtelEventSetUp>(this, game, __addr_AtelEventSetUp, h_AtelEventSetUp);

        _Common_obtainTreasureInit = new FhMethodHandle<Common_obtainTreasureInit>(this, game, __addr_Common_obtainTreasureInit, h_Common_obtainTreasureInit);

        _Common_obtainTreasureSilentlyInit = new FhMethodHandle<Common_obtainTreasureSilentlyInit>(this, game, __addr_Common_obtainTreasureSilentlyInit, h_Common_obtainTreasureSilentlyInit);

        _Common_isBrotherhoodUnpoweredRetInt = new FhMethodHandle<CT_RetInt_01B6>(this, game, __addr_CT_RetInt_01B6, h_Common_isBrotherhoodUnpoweredRetInt);
        _Common_upgradeBrotherhoodRetInt = new FhMethodHandle<Common_upgradeBrotherhoodRetInt>(this, game, __addr_CT_RetInt_01B7, h_Common_upgradeBrotherhoodRetInt);
        _Common_obtainBrotherhoodRetInt = new FhMethodHandle<Common_obtainBrotherhoodRetInt>(this, game, __addr_Common_obtainBrotherhoodRetInt, h_Common_obtainBrotherhoodRetInt);

        _TkSetLegendAbility = new FhMethodHandle<TkSetLegendAbility>(this, game, __addr_TkSetLegendAbility, h_TkSetLegendAbility);

        _Common_setPrimerCollected = new FhMethodHandle<Common_setPrimerCollected>(this, game, __addr_Common_setPrimerCollected, h_Common_setPrimerCollected);

        _Common_transitionToMap = new FhMethodHandle<Common_transitionToMap>(this, game, __addr_Common_transitionToMap, h_Common_transitionToMap);
        _Common_warpToMap = new FhMethodHandle<Common_warpToMap>(this, game, __addr_Common_warpToMap, h_Common_warpToMap);

        _SgEvent_showModularMenuInit = new FhMethodHandle<SgEvent_showModularMenuInit>(this, game, __addr_SgEvent_showModularMenuInit, h_SgEvent_showModularMenuInit);


        //_Common_playFieldVoiceLineInit = new FhMethodHandle<Common_playFieldVoiceLineInit>(this, game, h_Common_playFieldVoiceLineInit, offset: 0x0045cb70);
        //_Common_playFieldVoiceLineExec = new FhMethodHandle<Common_playFieldVoiceLineExec>(this, game, h_Common_playFieldVoiceLineExec, offset: 0x0045cd30);
        //_Common_playFieldVoiceLineResultInt = new FhMethodHandle<Common_playFieldVoiceLineResultInt>(this, game, h_Common_playFieldVoiceLineResultInt, offset: 0x0045d150);

        _Common_playFieldVoiceLineInit = FhUtil.get_fptr<Common_playFieldVoiceLineInit>(__addr_Common_playFieldVoiceLineInit);
        _Common_playFieldVoiceLineExec = FhUtil.get_fptr<Common_playFieldVoiceLineExec>(__addr_Common_playFieldVoiceLineExec);
        _Common_playFieldVoiceLineResultInt = FhUtil.get_fptr<Common_playFieldVoiceLineResultInt>(__addr_Common_playFieldVoiceLineResultInt);

        _Common_00D6Init = FhUtil.get_fptr<Common_00D6Init>(__addr_Common_00D6Init);
        _Common_00D6Exec = FhUtil.get_fptr<Common_00D6Exec>(__addr_Common_00D6Exec);
        _Common_00D6ResultInt = FhUtil.get_fptr<Common_00D6ResultInt>(__addr_Common_00D6ResultInt);



        // Common.01D1Init
        //_FUN_0085fb60 = new FhMethodHandle<FUN_0085fb60>(this, game, h_after_voiceline_init, offset: 0x0045fb60);
        // Common.01D1Exec
        //_FUN_0085fdb0 = new FhMethodHandle<FUN_0085fdb0>(this, game, h_after_voiceline_exec, offset: 0x0045fdb0);

        // Common.01D1Init
        _Common_01D1Init = FhUtil.get_fptr<Common_01D1Init>(__addr_Common_01D1Init);
        // Common.01D1Exec
        _Common_01D1Exec = FhUtil.get_fptr<Common_01D1Exec>(__addr_Common_01D1Exec);




        _Common_addPartyMember = new FhMethodHandle<Common_addPartyMember>(this, game, 0x0045b5a0, h_Common_addPartyMember);
        _Common_removePartyMember = new FhMethodHandle<Common_removePartyMember>(this, game, 0x0045b6c0, h_Common_removePartyMember);
        _Common_removePartyMemberLongTerm = new FhMethodHandle<Common_removePartyMemberLongTerm>(this, game, 0x0045aaf0, h_Common_removePartyMemberLongTerm);
        _Common_setWeaponVisibilty = new FhMethodHandle<Common_setWeaponInvisible>(this, game, 0x00456770, h_Common_setWeaponInvisible);
        _Common_putPartyMemberInSlot = new FhMethodHandle<Common_putPartyMemberInSlot>(this, game, 0x0045bc90, h_Common_putPartyMemberInSlot);


        _Common_pushParty = new FhMethodHandle<Common_pushParty>(this, game, 0x0045b350, h_Common_pushParty);
        _Common_popParty = new FhMethodHandle<Common_popParty>(this, game, 0x0045b3c0, h_Common_popParty);

        // getCurrentPartySlots
        _MsGetSavePartyMember = new FhMethodHandle<MsGetSavePartyMember>(this, game, __addr_MsGetSavePartyMember, h_MsGetSavePartyMember);


        _MsBtlListGroup = FhUtil.get_fptr<MsBtlListGroup>(__addr_MsBtlListGroup);
        _MsBattleExe = new FhMethodHandle<MsBattleExe>(this, game, __addr_MsBattleExe, h_MsBattleExe);
        _MsBattleLabelExe = FhUtil.get_fptr<MsBattleLabelExe>(__addr_MsBattleLabelExe);
        _FUN_00791820 = new FhMethodHandle<FUN_00791820>(this, game, 0x00391820, h_FUN_00791820);

        _MsBtlGetPos = new FhMethodHandle<MsBtlGetPos>(this, game, 0x003ac000, h_MsBtlGetPos);

        _MsBtlReadSetScene = new FhMethodHandle<MsBtlReadSetScene>(this, game, 0x00383ed0, h_MsBtlReadSetScene);

        _MsMonsterCapture = new FhMethodHandle<MsMonsterCapture>(this, game, __addr_MsMonsterCapture, h_MsMonsterCapture);
        _MsCalcCommand = new FhMethodHandle<MsCalcCommand>(this, game, __addr_MsCalcCommand, h_MsCalcCommand);
        _MsDamageCheckDeath = new FhMethodHandle<MsDamageCheckDeath>(this, game, __addr_MsDamageCheckDeath, h_MsDamageCheckDeath);
        _MsGetCommand = FhUtil.get_fptr<MsGetCommand>(__addr_MsGetCommand);
        _FUN_0078d100 = FhUtil.get_fptr<FUN_0078d100>(__addr_FUN_0078d100);
        _FUN_0078bb30 = FhUtil.get_fptr<FUN_0078bb30>(__addr_FUN_0078bb30);

        _FUN_00783bb0 = new FhMethodHandle<FUN_00783bb0>(this, game, __addr_FUN_00783bb0, h_FUN_00783bb0);
        _MsGetMon = FhUtil.get_fptr<MsGetMon>(__addr_MsGetMon);


        // giveItem
        _FUN_007905a0 = new FhMethodHandle<FUN_007905a0>(this, game, 0x003905a0, h_give_item);



        // readFromBin
        _FUN_007ab890 = new FhMethodHandle<FUN_007ab890>(this, game, 0x003ab890, h_read_from_bin);

        // getWeaponName
        _FUN_007a0d10 = new FhMethodHandle<FUN_007a0d10>(this, game, 0x003a0d10, h_get_weapon_name);
        // getWeaponModel
        _FUN_007a0c70 = new FhMethodHandle<FUN_007a0c70>(this, game, 0x003a0c70, h_get_weapon_model);
        // obtainTreasureCleanup
        _FUN_007993f0 = new FhMethodHandle<FUN_007993f0>(this, game, 0x003993f0, h_obtain_treasure_cleanup);


        _MsGetChr = FhUtil.get_fptr<MsGetChr>(__addr_MsGetChr);
        _MsGetComData = FhUtil.get_fptr<FhCall.MsGetComData>(FhCall.__addr_MsGetComData);
        _MsGetCommandUse = FhUtil.get_fptr<FhCall.MsGetCommandUse>(FhCall.__addr_MsGetCommandUse);
        _MsGetCommandMP = FhUtil.get_fptr<FhCall.MsGetCommandMP>(FhCall.__addr_MsGetCommandMP);
        _MsGetRamChrMonster = FhUtil.get_fptr<FhCall.MsGetRamChrMonster>(FhCall.__addr_MsGetRamChrMonster);
        _TODrawCrossBoxXYWHC2 = FhUtil.get_fptr<FhCall.TODrawCrossBoxXYWHC2>(FhCall.__addr_TODrawCrossBoxXYWHC2);

        _eiAbmParaGet = new FhMethodHandle<eiAbmParaGet>(this, game, __addr_eiAbmParaGet, h_eiAbmParaGet);
        _MsSetSaveParam = new FhMethodHandle<MsSetSaveParam>(this, game, __addr_MsSetSaveParam, h_MsSetSaveParam);
        _MsSetRamChrParam = new FhMethodHandle<MsSetRamChrParam>(this, game, __addr_MsSetRamChrParam, h_MsSetRamChrParam);
        _FUN_00a48910 = new FhMethodHandle<FUN_00a48910>(this, game, 0x00648910, h_FUN_00a48910);

        _MsApUp = new FhMethodHandle<MsApUp>(this, game, 0x00398a10, h_MsApUp);

        //delegate* unmanaged[Thiscall]<nint, nint, bool, bool> ph_openFile = &h_openFile;
        //openFile p_openFile = (x, y, z) => d_openFile(ph_openFile, x, y, z);
        //openFile temp = Marshal.GetDelegateForFunctionPointer<openFile>((nint)ph_openFile);
        _openFile = new FhMethodHandle<openFile>(this, game, 0x00208100, h_openFile);
        _readFile = FhUtil.get_fptr<readFile>(0x00208250);

        _FUN_0070aec0 = new FhMethodHandle<FUN_0070aec0>(this, game, 0x0030aec0, h_FUN_0070aec0);


        _ChN_ReadSystemMGRP = FhUtil.get_fptr<FhCall.ChN_ReadSystemMGRP>(FhCall.__addr_ChN_ReadSystemMGRP);

        _Common_loadModel = FhUtil.get_fptr<Common_loadModel>(0x0045ce70);
        _Common_0043 = FhUtil.get_fptr<Common_0043>(0x0045c810);
        _Common_linkFieldToBattleActor = FhUtil.get_fptr<Common_linkFieldToBattleActor>(0x0045ca00);

        _SndSepPlay = FhUtil.get_fptr<FhCall.SndSepPlay>(FhCall.__addr_SndSepPlay);


        _Map_800F = new FhMethodHandle<Map_800F>(this, game, 0x0051b1a0, h_Map_800F);


        _MsGetExcelData = FhUtil.get_fptr<MsGetExcelData>(__addr_MsGetExcelData);


        // obtainTreasure related
        _TkMsImportantSet = new FhMethodHandle<TkMsImportantSet>(this, game, __addr_TkMsImportantSet, h_TkMsImportantSet);
        _MsPayGIL = FhUtil.get_fptr<MsPayGIL>(__addr_MsPayGIL); // takeGil
        _SndSepPlaySimple = FhUtil.get_fptr<SndSepPlaySimple>(__addr_SndSepPlaySimple);
        _MsGetSaveWeapon = FhUtil.get_fptr<MsGetSaveWeapon>(__addr_MsGetSaveWeapon);
        _FUN_007ab930 = FhUtil.get_fptr<FUN_007ab930>(0x003ab930); // giveWeapon
        _AtelGetCurCtrlWork = FhUtil.get_fptr<AtelGetCurCtrlWork>(__addr_AtelGetCurCtrlWork);
        _MsFieldItemGet = FhUtil.get_fptr<MsFieldItemGet>(__addr_MsFieldItemGet);
        _TkMsGetRomItem = FhUtil.get_fptr<TkMsGetRomItem>(__addr_TkMsGetRomItem);
        _MsSaveItemUse = FhUtil.get_fptr<MsSaveItemUse>(__addr_MsSaveItemUse);
        _MsImportantName = FhUtil.get_fptr<MsImportantName>(__addr_MsImportantName);
        _CT_RetInt_0065 = FhUtil.get_fptr<CT_RetInt_0065>(__addr_CT_RetInt_0065);
        _CT_RetInt_006A = FhUtil.get_fptr<CT_RetInt_006A>(__addr_CT_RetInt_006A);
        _MsBtlGetInit = FhUtil.get_fptr<FhCall.MsBtlGetInit>(FhCall.__addr_MsBtlGetInit);
        _AtelGetMesWinWork = FhUtil.get_fptr<AtelGetMesWinWork>(__addr_AtelGetMesWinWork);
        _FUN_008b8910 = FhUtil.get_fptr<FUN_008b8910>(__addr_FUN_008b8910);
        _FUN_008bda20 = FhUtil.get_fptr<FUN_008bda20>(__addr_FUN_008bda20);
        _FUN_008b8930 = FhUtil.get_fptr<FUN_008b8930>(__addr_FUN_008b8930);
        _FUN_0086a0c0 = FhUtil.get_fptr<FUN_0086a0c0>(__addr_FUN_0086a0c0);


        _FUN_0086bec0 = new FhMethodHandle<FUN_0086bec0>(this, game, 0x0046bec0, h_FUN_0086bec0);
        _FUN_0086bea0 = new FhMethodHandle<FUN_0086bea0>(this, game, 0x0046bea0, h_FUN_0086bea0);


        _FUN_00656c90 = new FhMethodHandle<FUN_00656c90>(this, game, 0x00256c90, h_FUN_00656c90);

        _TkMenuAppearMainCmdWindow = new FhMethodHandle<TkMenuAppearMainCmdWindow>(this, game, __addr_TkMenuAppearMainCmdWindow, h_TkMenuAppearMainCmdWindow);

        // For loading texture from game
        _FUN_0065ee30 = FhUtil.get_fptr<FUN_0065ee30>(__addr_ClusterManager_FUN_0065ee30);
        _ClusterManager_loadPCluster = FhUtil.get_fptr<ClusterManager_loadPCluster>(__addr_ClusterManager_loadPCluster);
        _Phyre_PFramework_PApplication_FixupClusters = FhUtil.get_fptr<Phyre_PFramework_PApplication_FixupClusters>(__addr_Phyre_PFramework_PApplication_FixupClusters);
        _ClusterManager_releasePCluster = FhUtil.get_fptr<ClusterManager_releasePCluster>(__addr_ClusterManager_releasePCluster);
        _ClusterManager_getPClusterByName = FhUtil.get_fptr<ClusterManager_getPClusterByName>(__addr_ClusterManager_getPClusterByName);
        _fiosUnifyFilename = FhUtil.get_fptr<fiosUnifyFilename>(__addr_fiosUnifyFilename);

        // Non-loading FMV
        _graphicInitFMVPlayer = new FhMethodHandle<graphicInitFMVPlayer>(this, game, __addr_graphicInitFMVPlayer, h_graphicInitFMVPlayer);

        foreach (byte[] script in customScripts)
        {
            customScriptHandles.Add(GCHandle.Alloc(script, GCHandleType.Pinned));
        }

        //for (int i = 0; i < rawCustomStrings.Length; i++) {
        //    byte[] text = rawCustomStrings[i];
        //    customStrings[i] = new CustomString(text);
        //}

        _FmodVoice_dataChange = new FhMethodHandle<FmodVoice_dataChange>(this, game, __addr_FmodVoice_dataChange, h_FmodVoice_dataChange);
        var _FMOD_EventSystem_load_pointer = FhUtil.get_at<nint>(__addr_FMOD_EventSystem_load);
        _FMOD_EventSystem_load = Marshal.GetDelegateForFunctionPointer<FMOD_EventSystem_load>(_FMOD_EventSystem_load_pointer);
        //_FMOD_EventSystem_load = new FhMethodHandle<FMOD_EventSystem_load>(this, _FMOD_EventSystem_load_pointer, h_FMOD_EventSystem_load);

        //_FfxFmod_soundInit_setLang = new FhMethodHandle<FfxFmod_soundInit_setLang>(this, game, __addr_FfxFmod_soundInit_setLang, h_FfxFmod_soundInit_setLang);

        _LocalizationManager_Initialize = new FhMethodHandle<LocalizationManager_Initialize>(this, game, __addr_LocalizationManager_Initialize, h_LocalizationManager_Initialize);
        _LocalizationManager_GetInstance = FhUtil.get_fptr<LocalizationManager_GetInstance>(__addr_LocalizationManager_GetInstance);
        _FfxFmod_soundInit = FhUtil.get_fptr<FfxFmod_soundInit>(__addr_FfxFmod_soundInit);
        _FmodVoice_initList = FhUtil.get_fptr<FmodVoice_initList>(__addr_FmodVoice_initList);


        // Custom namespace
        _AtelInitTotal = new FhMethodHandle<AtelInitTotal>(this, game, __addr_AtelInitTotal, h_AtelInitTotal);

        // Airship
        _FUN_00867370 = FhUtil.get_fptr<FUN_00867370>(__addr_FUN_00867370);
        _FUN_008671d0 = FhUtil.get_fptr<FUN_008671d0>(__addr_FUN_008671d0);
        _Map_show2DLayerResultInt = FhUtil.get_fptr<Map_show2DLayerResultInt>(__addr_Map_show2DLayerResultInt);
        _Map_hide2DLayerResultInt = FhUtil.get_fptr<Map_hide2DLayerResultInt>(__addr_Map_hide2DLayerResultInt);

        // Drawing
        _TOMkpCrossExtMesFontLClutTypeRGBA = FhUtil.get_fptr<TOMkpCrossExtMesFontLClutTypeRGBA>(__addr_TOMkpCrossExtMesFontLClutTypeRGBA);
        _ToMakeBtlEasyFont = FhUtil.get_fptr<ToMakeBtlEasyFont>(__addr_ToMakeBtlEasyFont);

        _PrepareMenuList = new FhMethodHandle<PrepareMenuList>(this, game, __addr_PrepareMenuList, h_PrepareMenuList);
        _UpdateCustomizationMenuState = new FhMethodHandle<UpdateCustomizationMenuState>(this, game, __addr_UpdateCustomizationMenuState, h_UpdateCustomizationMenuState);
        _DrawCustomizationMenu = new FhMethodHandle<DrawCustomizationMenu>(this, game, __addr_DrawCustomizationMenu, h_DrawCustomizationMenu);
        _MsGetRomKaizou = FhUtil.get_fptr<MsGetRomKaizou>(__addr_MsGetRomKaizou);
        _MsGetRomAbility = FhUtil.get_fptr<MsGetRomAbility>(__addr_MsGetRomAbility);

        _FUN_008c1c70 = FhUtil.get_fptr<FUN_008c1c70>(__addr_FUN_008c1c70);
        _TODrawMenuPlateXYWHType = FhUtil.get_fptr<TODrawMenuPlateXYWHType>(__addr_TODrawMenuPlateXYWHType);
        _FUN_008f8bb0 = FhUtil.get_fptr<FUN_008f8bb0>(__addr_FUN_008f8bb0);
        _TODrawScissorXYWH = FhUtil.get_fptr<TODrawScissorXYWH>(__addr_TODrawScissorXYWH);
        _FUN_008d5d20 = FhUtil.get_fptr<FUN_008d5d20>(__addr_FUN_008d5d20);
        _FUN_008c0f40 = FhUtil.get_fptr<FUN_008c0f40>(__addr_FUN_008c0f40);
        _FUN_008c1350_DrawScissor512x416 = FhUtil.get_fptr<FUN_008c1350_DrawScissor512x416>(__addr_FUN_008c1350_DrawScissor512x416);
        _FUN_008d5dc0 = FhUtil.get_fptr<FUN_008d5dc0>(__addr_FUN_008d5dc0);
        _FUN_008e6cc0 = FhUtil.get_fptr<FUN_008e6cc0>(__addr_FUN_008e6cc0);
        _FUN_008d6630 = FhUtil.get_fptr<FUN_008d6630>(__addr_FUN_008d6630);
    }

    public static int ignore_this = 11;
    public static int h_Map_800F(AtelBasicWorker* work, int* storage, AtelStack* atelStack)
    {
        int param_1 = atelStack->values.as_int()[0];
        if (param_1 == ignore_this)
        {
            atelStack->pop_int();
            return 1;
        }
        return _Map_800F.orig_fptr(work, storage, atelStack);
    }

    public static bool h_openFile(nint _this, nint filename, bool readOnly, nint unknown_1, nint unknown_2, nint unknown_3)
    {
        string x = Marshal.PtrToStringAnsi(filename);
        logger.Debug($"{_this}, {x}, {readOnly}, {unknown_1}, {unknown_2}, {unknown_3}");
        var result = _openFile.orig_fptr(_this, filename, readOnly, unknown_1, unknown_2, unknown_3);
        logger.Debug($"{result}, {*(int*)_this}, {*(int*)((int)_this + 4)}");
        return result;
    }

    public static uint h_FUN_0070aec0(nint _this, uint voice_id, uint param_2)
    {

        return _FUN_0070aec0.orig_fptr(_this, voice_id, param_2);
    }

    public bool hook()
    {
        return _Common_obtainTreasureInit.hook() && _Common_obtainTreasureSilentlyInit.hook() && _Common_obtainBrotherhoodRetInt.hook()
            && _TkSetLegendAbility.hook() && _Common_setPrimerCollected.hook()
            && _AtelEventSetUp.hook() && _Common_transitionToMap.hook() && _Common_warpToMap.hook()
            && _SgEvent_showModularMenuInit.hook()
            && _Common_addPartyMember.hook() && _Common_removePartyMember.hook() && _Common_removePartyMemberLongTerm.hook() && _Common_setWeaponVisibilty.hook()
            && _Common_putPartyMemberInSlot.hook() && _Common_pushParty.hook() && _Common_popParty.hook() && _MsBattleExe.hook() && _FUN_00791820.hook()
            && _MsApUp.hook() && _MsBtlReadSetScene.hook() && _MsMonsterCapture.hook() && _FUN_00783bb0.hook() && _MsCalcCommand.hook() && _MsDamageCheckDeath.hook() // && _Map_800F.hook() //_MsBtlGetPos.hook()
            && _eiAbmParaGet.hook() && _MsSetSaveParam.hook() && _MsSetRamChrParam.hook() // && _FUN_00a48910.hook()
            && _FUN_0086bec0.hook() && _FUN_0086bea0.hook() // Custom strings
            && _graphicInitFMVPlayer.hook() && _FmodVoice_dataChange.hook()
            && _AtelInitTotal.hook()
            && _LocalizationManager_Initialize.hook()
            && _TkMenuAppearMainCmdWindow.hook()
            && _PrepareMenuList.hook() && _UpdateCustomizationMenuState.hook() && _DrawCustomizationMenu.hook();
        //&& _FUN_00656c90.hook() && _FUN_0065ee30.hook();
        //&& _openFile.hook() && _FUN_0070aec0.hook();
        //&& _MsCheckLeftWindow.hook() && _MsCheckUseCommand.hook() && _TOBtlDrawStatusLimitGauge.hook();

    }

    private static void set(byte* code_ptr, uint offset, AtelInst opcode)
    {
        byte* ptr = code_ptr + offset;
        foreach (byte b in opcode.to_bytes())
        {
            *ptr = b;
            ptr++;
        }
    }
    private static void set(byte* code_ptr, uint[] offsets, AtelInst opcode)
    {
        foreach (uint offset in offsets)
        {
            set(code_ptr, offset, opcode);
        }
    }

    private static void set(byte* code_ptr, uint offset, AtelInst[] opcodes)
    {
        byte* ptr = code_ptr + offset;
        foreach (AtelInst op in opcodes)
        {
            foreach (byte b in op.to_bytes())
            {
                *ptr = b;
                ptr++;
            }
        }
    }
    private static void set(byte* code_ptr, uint[] offsets, AtelInst[] opcodes)
    {
        foreach (uint offset in offsets)
        {
            set(code_ptr, offset, opcodes);
        }
    }

    private static void move(byte* code_ptr, uint sourceOffset, int moveBy, int size)
    {
        Span<Byte> source = new(code_ptr + sourceOffset, size);
        Span<Byte> destination = new(code_ptr + sourceOffset + moveBy, size);

        Span<Byte> destinationSource;
        Span<Byte> destinationDestination;
        int destinationSize = Math.Abs(moveBy);
        if (moveBy < 0)
        {
            destinationSource = new(code_ptr + sourceOffset + moveBy, destinationSize);
            destinationDestination = new(code_ptr + sourceOffset + moveBy + size, destinationSize);
        }
        else
        {
            destinationSource = new(code_ptr + sourceOffset + size, destinationSize);
            destinationDestination = new(code_ptr + sourceOffset, destinationSize);
        }

        byte[] temp = new byte[destinationSize];
        destinationSource.CopyTo(temp);

        source.CopyTo(destination);
        temp.CopyTo(destinationDestination);
    }



    private static byte* h_FUN_0086bec0(int param_1)
    {
        byte* result;
        if ((param_1 & 0x8000) != 0)
        {
            int custom_index = param_1 & 0x7FFF;
            result = customStrings[custom_index].encoded;
            //result = (byte*)customStringHandles[custom_index].AddrOfPinnedObject();
            //FhEncoding.compute_decode_buffer_size(result);
            //string decoded = FhEncoding.Us.to_string(result);
            logger.Debug(customStrings[custom_index].decoded);
        }
        else
        {
            // May crash if called with invalid index
            result = _FUN_0086bec0.orig_fptr(param_1);
        }

        return result;
    }
    private static short h_FUN_0086bea0(int param_1)
    {
        short result;
        if ((param_1 & 0x8000) != 0)
        {
            int custom_index = param_1 & 0x7FFF;
            result = customStrings[custom_index].metadata;
        }
        else
        {
            result = _FUN_0086bea0.orig_fptr(param_1);
        }

        return result;
    }

    private static readonly byte NEWLINE = 0x03;
    private static readonly byte TIME = 0x09;
    private static readonly byte CHOICE = 0x10;

    //private static readonly List<GCHandle> customStringHandles = [];
    //public static readonly byte[][] customStrings = {
    //    //new byte[][] {
    //    //    [TIME, 0x30],
    //    //    FhEncoding.Us.to_bytes("Ready to fight Sin?"),
    //    //    [NEWLINE, CHOICE, 0x30],
    //    //    FhEncoding.Us.to_bytes("Yes"),
    //    //    [NEWLINE, CHOICE, 0x31],
    //    //    FhEncoding.Us.to_bytes("No"),
    //    //}.SelectMany(x => x).ToArray(),
    //    //FhEncoding.Us.to_bytes("{TIME:0}Ready to fight {COLOR:BLUE}Sin{COLOR:WHITE}?\n{CHOICE:0}Yes\n{CHOICE:1}No"),
    //};

    public struct ManagedCustomString
    {
        public byte[] encoded;

        public ManagedCustomString(ReadOnlySpan<byte> text, FhEncodingFlags encodingFlags = default)
        {

            int encodedLength = FhEncoding.compute_encode_buffer_size(text, flags: encodingFlags);
            this.encoded = new byte[encodedLength + 1];
            int actual_size = FhEncoding.encode(text, encoded, flags: encodingFlags);
        }
        public ManagedCustomString(string text, FhEncodingFlags encodingFlags = default)
        {

            ReadOnlySpan<byte> utf8String = Encoding.UTF8.GetBytes(text);

            int encodedLength = FhEncoding.compute_encode_buffer_size(utf8String, flags: encodingFlags);
            this.encoded = new byte[encodedLength + 1];
            int actual_size = FhEncoding.encode(utf8String, encoded, flags: encodingFlags);
        }
    }
    public struct NativeCustomString
    {
        public byte* encoded;
        public int encodedLength;
        public string decoded;
        public int choices;
        public int flags;

        public NativeCustomString(ReadOnlySpan<byte> text, int choices = 0, int flags = 0, FhEncodingFlags encodingFlags = default)
        {
            this.choices = choices;
            this.flags = flags;

            this.decoded = Encoding.UTF8.GetString(text);

            this.encodedLength = FhEncoding.compute_encode_buffer_size(text, flags: encodingFlags);
            this.encoded = (byte*)NativeMemory.AllocZeroed((nuint)encodedLength + 1);
            int actual_size = FhEncoding.encode(text, new Span<byte>(encoded, encodedLength), flags: encodingFlags);
        }

        public NativeCustomString(string text, int choices = 0, int flags = 0, FhEncodingFlags encodingFlags = default)
        {
            this.choices = choices;
            this.flags = flags;
            this.decoded = text;

            ReadOnlySpan<byte> utf8String = Encoding.UTF8.GetBytes(text);

            this.encodedLength = FhEncoding.compute_encode_buffer_size(utf8String, flags: encodingFlags);
            this.encoded = (byte*)NativeMemory.AllocZeroed((nuint)encodedLength + 1);
            int actual_size = FhEncoding.encode(utf8String, new Span<byte>(encoded, encodedLength), flags: encodingFlags);
        }

        public readonly void Free()
        {
            NativeMemory.Free(encoded);
        }

        public readonly short metadata => (short)((choices << 8) | flags);
    }
}