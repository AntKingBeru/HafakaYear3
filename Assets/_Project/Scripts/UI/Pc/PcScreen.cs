// The PC's monitor: an idle view with the latest notice, and – while in use – the home, order and newspaper pages.
// "Pay Rent" takes the place of "Order Items" until the rent is paid.
using Hafaka.Core;
using Hafaka.News;
using Hafaka.Items;
using Hafaka.Shifts;
using Hafaka.Economy;
using Hafaka.Supplier;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hafaka.UI.Pc
{
    public class PcScreen : UIScreen
    {
        private enum Page { Home, Orders, Newspaper }

        [SerializeField] private ShiftCycleController cycle;
        [SerializeField] private SupplierService supplier;
        [SerializeField] private ItemCatalog catalog;
        [SerializeField] private Wallet wallet;
        [SerializeField] private RentLedger rent;
        [SerializeField] private NewsDesk news;

        private Page _page = Page.Home;
        private PcOrderPage _orders;
        private VisualElement _idleView;
        private VisualElement _homePage;
        private VisualElement _ordersPage;
        private VisualElement _newsPage;
        private Label _idleNotice;
        private Label _homeStatus;
        private Label _paperTitle;
        private Label _articleTitle;
        private Label _articleText;
        private Button _payButton;
        private Button _orderButton;
        private Button _newsButton;
        private Button _endDayButton;

        private void Awake()
        {
            if (!cycle || !supplier || !catalog || !wallet || !rent || !news)
                Debug.LogError("[PcScreen] Cycle, Supplier, Catalog, Wallet, Rent and News must be assigned.", this);
        }

        protected override void BindScreen()
        {
            _idleView = Find<VisualElement>("idle-view");
            _idleNotice = Find<Label>("idle-notice");
            _homePage = Find<VisualElement>("home-page");
            _ordersPage = Find<VisualElement>("orders-page");
            _newsPage = Find<VisualElement>("news-page");
            _homeStatus = Find<Label>("home-status");
            _paperTitle = Find<Label>("paper-title");
            _articleTitle = Find<Label>("article-title");
            _articleText = Find<Label>("article-text");

            _payButton = BindButton("pay-rent-button", HandlePayRent);
            _orderButton = BindButton("order-button", HandleOpenOrders);
            _newsButton = BindButton("news-button", HandleOpenNewspaper);
            _endDayButton = BindButton("end-day-button", HandleEndDay);
            BindButton("leave-button", Close);
            BindButton("orders-back-button", HandleBack);
            BindButton("news-back-button", HandleBack);

            _orders = new PcOrderPage(supplier, catalog, wallet, Find<ScrollView>("item-list"), Find<Label>("money-label"),
                                      Find<Label>("space-label"), Find<Label>("order-label"), Find<Label>("order-status"));
        }

        protected override void Subscribe(GameEventsRelay relay)
        {
            relay.OnPcUseRequested.AddListener(HandleUseRequested);
            relay.OnDayPhaseChanged.AddListener(HandleDayPhaseChanged);
            relay.OnRentChanged.AddListener(HandleAmountChanged);
            relay.OnMoneyChanged.AddListener(HandleAmountChanged);
            relay.OnNewspaperPublished.AddListener(HandleNewspaperPublished);
        }

        protected override void Unsubscribe(GameEventsRelay relay)
        {
            relay.OnPcUseRequested.RemoveListener(HandleUseRequested);
            relay.OnDayPhaseChanged.RemoveListener(HandleDayPhaseChanged);
            relay.OnRentChanged.RemoveListener(HandleAmountChanged);
            relay.OnMoneyChanged.RemoveListener(HandleAmountChanged);
            relay.OnNewspaperPublished.RemoveListener(HandleNewspaperPublished);
        }

        protected override void OnBound()
        {
            base.OnBound();
            ShowPage(_page);
        }

        // NOTE: Told after the tracker heard it, so PcCameraFocus still holds the player until the camera is home.
        protected override void OnClosed()
        {
            _page = Page.Home;
            if (IsBound)
                Redraw();
            RaiseStateChanged(false);
        }

        private void HandleUseRequested()
        {
            if (IsOpen)
                return;
            Open();
            if (!IsOpen)
                return;
            ShowPage(Page.Home);
            RaiseStateChanged(true);
        }

        private void HandleDayPhaseChanged(int day, DayPhase phase) => Redraw();
        private void HandleAmountChanged(int amount) => Redraw();
        private void HandleNewspaperPublished(NewspaperIssue issue) => Redraw();

        private void HandlePayRent() => rent.TryPay(); // NOTE: OnRentChanged redraws – Order Items takes this button's place.
        private void HandleOpenOrders() => ShowPage(Page.Orders);
        private void HandleBack() => ShowPage(Page.Home);

        private void HandleOpenNewspaper()
        {
            news.MarkRead();
            ShowPage(Page.Newspaper);
        }

        private void HandleEndDay()
        {
            Close();
            cycle.EndDay();
        }

        private void ShowPage(Page page)
        {
            _page = page;
            if (page == Page.Orders)
                _orders.Show();
            Redraw();
        }

        private void Redraw()
        {
            var isAfterHours = cycle.Phase == DayPhase.AfterHours;

            SetShown(_idleView, !IsOpen);
            _idleNotice.text = PcTexts.Notice(cycle.Phase, cycle.IsLastShift, rent, news);

            SetShown(_homePage, _page == Page.Home);
            SetShown(_ordersPage, _page == Page.Orders);
            SetShown(_newsPage, _page == Page.Newspaper);

            _homeStatus.text = PcTexts.Status(cycle.Phase, cycle.IsLastShift, rent, wallet.Balance);
            SetShown(_payButton, rent.IsDue);
            SetShown(_orderButton, !rent.IsDue);
            _payButton.text = $"Pay Rent ({rent.Outstanding})";
            _payButton.SetEnabled(wallet.Balance >= rent.Outstanding);
            _orderButton.SetEnabled(isAfterHours && !cycle.IsLastShift);
            _endDayButton.SetEnabled(isAfterHours);

            // NOTE: No newspaper on day 1.
            SetShown(_newsButton, news.CurrentIssue != null);
            _newsButton.text = news.HasUnread ? "Newspaper (new)" : "Newspaper";
            _paperTitle.text = GameConfig.Newspaper.PaperTitle;
            _articleTitle.text = GameConfig.Newspaper.ArticleTitle;
            _articleText.text = PcTexts.Article(news.CurrentIssue);
        }

        private static void RaiseStateChanged(bool isInUse)
        {
            if (GameEventsRelay.TryGet(out var relay))
                relay.OnPcStateChanged.Invoke(isInUse);
        }
    }
}