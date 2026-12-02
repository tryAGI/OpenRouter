
#nullable enable

namespace OpenRouter
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListOrganizationMembersResponseDataItem
    {
        /// <summary>
        /// Email address of the member<br/>
        /// Example: jane.doe@example.com
        /// </summary>
        /// <example>jane.doe@example.com</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Email { get; set; }

        /// <summary>
        /// The member's SCIM user ID, which your identity provider stores for their OpenRouter account (Okta shows it as External ID); not the SCIM `externalId` attribute. Set when your organization's SCIM directory provisions, updates or syncs the member. Null when this organization's directory did not provision the member (for example, they were invited, signed up directly, or provisioned by another organization's directory) or has not synced them yet. Members can keep their last synced value after the directory is removed.<br/>
        /// Example: scim_usr_3J9P6a5UiLQcpRMGx4bdOVrKceF
        /// </summary>
        /// <example>scim_usr_3J9P6a5UiLQcpRMGx4bdOVrKceF</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("external_id")]
        public string? ExternalId { get; set; }

        /// <summary>
        /// First name of the member<br/>
        /// Example: Jane
        /// </summary>
        /// <example>Jane</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("first_name")]
        public string? FirstName { get; set; }

        /// <summary>
        /// User ID of the organization member<br/>
        /// Example: user_2dHFtVWx2n56w6HkM0000000000
        /// </summary>
        /// <example>user_2dHFtVWx2n56w6HkM0000000000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Last name of the member<br/>
        /// Example: Doe
        /// </summary>
        /// <example>Doe</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_name")]
        public string? LastName { get; set; }

        /// <summary>
        /// Role of the member in the organization. `org:viewer` is coming soon and not yet available. Once launched, it has read-only organization access: it can view organization settings, billing and workspaces but not change them. Workspace roles can still grant write access in specific workspaces.<br/>
        /// Example: org:member
        /// </summary>
        /// <example>org:member</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::OpenRouter.JsonConverters.ListOrganizationMembersResponseDataItemRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::OpenRouter.ListOrganizationMembersResponseDataItemRole Role { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOrganizationMembersResponseDataItem" /> class.
        /// </summary>
        /// <param name="email">
        /// Email address of the member<br/>
        /// Example: jane.doe@example.com
        /// </param>
        /// <param name="id">
        /// User ID of the organization member<br/>
        /// Example: user_2dHFtVWx2n56w6HkM0000000000
        /// </param>
        /// <param name="role">
        /// Role of the member in the organization. `org:viewer` is coming soon and not yet available. Once launched, it has read-only organization access: it can view organization settings, billing and workspaces but not change them. Workspace roles can still grant write access in specific workspaces.<br/>
        /// Example: org:member
        /// </param>
        /// <param name="externalId">
        /// The member's SCIM user ID, which your identity provider stores for their OpenRouter account (Okta shows it as External ID); not the SCIM `externalId` attribute. Set when your organization's SCIM directory provisions, updates or syncs the member. Null when this organization's directory did not provision the member (for example, they were invited, signed up directly, or provisioned by another organization's directory) or has not synced them yet. Members can keep their last synced value after the directory is removed.<br/>
        /// Example: scim_usr_3J9P6a5UiLQcpRMGx4bdOVrKceF
        /// </param>
        /// <param name="firstName">
        /// First name of the member<br/>
        /// Example: Jane
        /// </param>
        /// <param name="lastName">
        /// Last name of the member<br/>
        /// Example: Doe
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListOrganizationMembersResponseDataItem(
            string email,
            string id,
            global::OpenRouter.ListOrganizationMembersResponseDataItemRole role,
            string? externalId,
            string? firstName,
            string? lastName)
        {
            this.Email = email ?? throw new global::System.ArgumentNullException(nameof(email));
            this.ExternalId = externalId;
            this.FirstName = firstName;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.LastName = lastName;
            this.Role = role;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOrganizationMembersResponseDataItem" /> class.
        /// </summary>
        public ListOrganizationMembersResponseDataItem()
        {
        }

    }
}