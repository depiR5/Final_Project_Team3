using Demo_BLL.DTOs;

namespace Demo_BLL.Interfaces
{
    public interface IStoreService
    {
        // Onboarding
        Task<OnboardingState> GetOnboardingStateAsync(Guid userId, CancellationToken cancellationToken = default);

        Task<SlugCheckResult> CheckSlugAsync(Guid userId, string? slug, CancellationToken cancellationToken = default);

        /// <summary>Step 1: creates the owner's store (or updates its name and link while still a draft).</summary>
        Task<OperationResult> SaveStoreNameAsync(Guid userId, SaveStoreNameRequest request, CancellationToken cancellationToken = default);

        /// <summary>Step 2: saves the store profile and sends the application for review.</summary>
        Task<OperationResult> SubmitProfileAsync(Guid userId, SubmitStoreProfileRequest request, CancellationToken cancellationToken = default);

        // Dashboard
        Task<OwnerStoreDto?> GetOwnerStoreAsync(Guid userId, CancellationToken cancellationToken = default);

        Task<OperationResult> UpdateSettingsAsync(Guid userId, UpdateStoreSettingsRequest request, CancellationToken cancellationToken = default);

        Task<OperationResult> SetPublishedAsync(Guid userId, bool publish, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ProductRowDto>> GetProductsAsync(Guid userId, CancellationToken cancellationToken = default);

        Task<OrdersPageDto> GetOrdersAsync(Guid userId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<CustomerRowDto>> GetCustomersAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Store page by link. Returns null when the store does not exist, or is not live and the viewer is not
        /// one of its owners.
        /// </summary>
        Task<OwnerStoreDto?> GetStoreForViewerAsync(string slug, Guid? viewerUserId, CancellationToken cancellationToken = default);


        Task<ProductEditDto?> GetProductForEditAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
        Task<OperationResult> SaveProductAsync(Guid userId, SaveProductRequest request, CancellationToken cancellationToken = default);
        Task<OperationResult> DeleteProductAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);


        Task<OrderDetailsDto?> GetOrderDetailsAsync(Guid userId, Guid orderId, CancellationToken cancellationToken = default);
        Task<OperationResult> UpdateOrderStatusAsync(Guid userId, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default);

        Task<OperationResult> UpdateStoreSettingsAsync(
            Guid userId,
            UpdateStoreSettingsRequest request,
            CancellationToken cancellationToken = default);
    }
}
