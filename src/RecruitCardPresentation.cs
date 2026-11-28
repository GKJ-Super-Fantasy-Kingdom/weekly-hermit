using System;
using HarmonyLib;
using SuperFantasyKingdom;
using SuperFantasyKingdom.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace WeeklyHermit
{
    internal sealed class RecruitCardPresentation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler
    {
        private static readonly AccessTools.FieldRef<UICardUnit, TextMeshProUGUI> Description =
            AccessTools.FieldRefAccess<UICardUnit, TextMeshProUGUI>("description");
        private static readonly AccessTools.FieldRef<UICardUnit, Image> Frame =
            AccessTools.FieldRefAccess<UICardUnit, Image>("card");
        private static readonly AccessTools.FieldRef<UICardUnit, Sprite> DefaultFrame =
            AccessTools.FieldRefAccess<UICardUnit, Sprite>("spriteCardDefault");
        private static readonly AccessTools.FieldRef<UICardUnit, Sprite> SelectedFrame =
            AccessTools.FieldRefAccess<UICardUnit, Sprite>("spriteCardSelected");
        [SerializeField] private RecruitCardOutline outline;
        [SerializeField] private Button action;
        [SerializeField] private UICardUnit card;
        private InputSystemUIInputModule inputModule;
        private PointerEventData pointer;
        private bool pressed;
        private bool keyboardNavigation;

        internal static void Apply(UICardUnit card, UnitBase unit)
        {
            if (!card || !unit) return;
            var description = Description(card);
            if (description && description.richText)
                FormatDescription(description, unit);

            // A priced unit has a separate Buy button. Keep the focus cue on its card
            // only while confirming the selected control would recruit that unit.
            var purchase = card.GetComponent<RecruitPurchase>();
            var action = purchase ? purchase.Button : card.GetCardButton();
            var frame = Frame(card);
            if (!action || !RecruitCardOutline.Supports(frame)) return;
            var feedback = action.gameObject.AddComponent<RecruitCardPresentation>();
            feedback.action = action;
            feedback.card = card;
            feedback.outline = RecruitCardOutline.Create(frame);
        }

        public void OnPointerEnter(PointerEventData data) => pointer = data;

        public void OnPointerExit(PointerEventData data)
        {
            if (pointer != data) return;
            pointer = null;
            pressed = false;
        }

        public void OnPointerDown(PointerEventData data)
        {
            if (data.button == PointerEventData.InputButton.Left && action && action.IsInteractable())
                pressed = true;
        }

        public void OnPointerUp(PointerEventData data)
        {
            if (data.button == PointerEventData.InputButton.Left)
                pressed = false;
        }

        private void LateUpdate()
        {
            if (!outline || !action) return;
            var events = EventSystem.current;
            BindInput(events ? events.currentInputModule as InputSystemUIInputModule : null);
            bool gamepad = GamepadManager.Instance && GamepadManager.Instance.IsGamepadInUse();
            bool actionable = action.isActiveAndEnabled && action.IsInteractable();
            if (!actionable) pressed = false;
            var hit = pointer?.pointerCurrentRaycast.gameObject;
            bool hovered = hit && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hit) == gameObject;
            bool selected = events && events.currentSelectedGameObject == gameObject;
            bool useSelection = gamepad || keyboardNavigation;
            bool showCue = actionable && (useSelection ? selected : hovered || pressed);
            outline.enabled = showCue;

            // The EventSystem keeps its selected object when mouse input takes over.
            // Clear that card's selected sprite at rest, including after a mouse press.
            if (!card || action != card.GetCardButton()) return;
            var frame = Frame(card);
            if (!frame) return;
            if (!showCue && frame.sprite == SelectedFrame(card))
                frame.sprite = DefaultFrame(card);
            else if (showCue && useSelection && frame.sprite == DefaultFrame(card))
                frame.sprite = SelectedFrame(card);
        }

        private void BindInput(InputSystemUIInputModule input)
        {
            if (inputModule == input) return;
            if (inputModule)
            {
                Listen(inputModule.move, OnNavigate, false);
                Listen(inputModule.submit, OnNavigate, false);
                Listen(inputModule.point, OnPointer, false);
                Listen(inputModule.leftClick, OnPointer, false);
            }
            inputModule = input;
            if (inputModule)
            {
                Listen(inputModule.move, OnNavigate, true);
                Listen(inputModule.submit, OnNavigate, true);
                Listen(inputModule.point, OnPointer, true);
                Listen(inputModule.leftClick, OnPointer, true);
            }
        }

        private static void Listen(InputActionReference reference, Action<InputAction.CallbackContext> handler, bool attach)
        {
            var input = reference ? reference.action : null;
            if (input == null) return;
            if (attach) input.performed += handler;
            else input.performed -= handler;
        }

        private void OnNavigate(InputAction.CallbackContext context)
        {
            keyboardNavigation = context.control?.device is Keyboard;
        }

        private void OnPointer(InputAction.CallbackContext context)
        {
            // Unity can retain keyboard selection when the player takes over with a mouse.
            if (context.control?.device is Pointer)
                keyboardNavigation = false;
        }

        private void OnDisable()
        {
            BindInput(null);
            pointer = null;
            pressed = false;
            keyboardNavigation = false;
            if (outline) outline.enabled = false;
        }

        private static void FormatDescription(TextMeshProUGUI description, UnitBase unit)
        {
            string role = Helper.Instance.GetRoleTitle(unit.GetRole());
            string attack = Helper.Instance.GetAttackTypeTitle(unit.GetAttackType());
            if (string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(attack)) return;

            // Preserve the quote and font size. Fall back to the text comparison if
            // the native sprites do not fit or are missing from this font's atlas.
            string quote = description.text;
            string roleIcon = KeywordIcon(unit.GetRole() switch
            {
                UnitRole.Damage => EffectKeywordType.Damage,
                UnitRole.Support => EffectKeywordType.Support,
                UnitRole.Tank => EffectKeywordType.Tank,
                _ => (EffectKeywordType?)null
            });
            string attackIcon = KeywordIcon(unit.GetAttackType() switch
            {
                UnitAttackType.Melee => EffectKeywordType.Melee,
                UnitAttackType.Ranged => EffectKeywordType.Ranged,
                UnitAttackType.Magic => EffectKeywordType.Mage,
                UnitAttackType.Summoner => EffectKeywordType.Summoner,
                _ => (EffectKeywordType?)null
            });
            if (roleIcon != "" && attackIcon != "")
            {
                string heading = $"<size=85%><color=#40223B><nobr>{roleIcon} {role}</nobr>  <nobr>{attackIcon} {attack}</nobr></color></size>";
                description.text = $"{heading}\n{quote}";
                description.ForceMeshUpdate(ignoreActiveState: true);
                // The prefab's textInfo can be uninitialized until the card is rendered.
                if (!description.isTextOverflowing)
                    return;
            }

            description.text = $"<color=#40223B>{role} / {attack}</color>\n{quote}";
            description.ForceMeshUpdate(ignoreActiveState: true);
            if (description.isTextOverflowing)
                description.text = quote;
        }

        private static string KeywordIcon(EffectKeywordType? keyword)
        {
            var dictionary = EffectKeywordDictionaryManager.Instance;
            var entry = dictionary && keyword.HasValue ? dictionary.Get(keyword.Value) : null;
            return entry && entry.icon?.StartsWith("<sprite", System.StringComparison.Ordinal) == true ? entry.icon : "";
        }
    }
}
