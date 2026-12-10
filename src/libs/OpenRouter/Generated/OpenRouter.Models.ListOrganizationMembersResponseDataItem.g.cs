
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
        /// The member's user ID at your identity provider. When OpenRouter has set your organization's SSO connection to copy a SCIM attribute (for Entra, the object ID), it is that value, recorded when your SCIM directory provisions the member. Otherwise it is the user ID your identity provider sends when the member signs in through that connection (for Okta, `id` = `user.id`; for other identity providers, contact support), recorded after that sign-in. Set for members your organization's SCIM directory provisioned, once OpenRouter syncs them. Null before then, or when this organization's directory did not provision the member. Members can keep their last synced value after the directory is removed.<br/>
        /// Example: 00u1a2b3c4D5e6F7g8h9
        /// </summary>
        /// <example>00u1a2b3c4D5e6F7g8h9</example>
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
        /// The member's user ID at your identity provider. When OpenRouter has set your organization's SSO connection to copy a SCIM attribute (for Entra, the object ID), it is that value, recorded when your SCIM directory provisions the member. Otherwise it is the user ID your identity provider sends when the member signs in through that connection (for Okta, `id` = `user.id`; for other identity providers, contact support), recorded after that sign-in. Set for members your organization's SCIM directory provisioned, once OpenRouter syncs them. Null before then, or when this organization's directory did not provision the member. Members can keep their last synced value after the directory is removed.<br/>
        /// Example: 00u1a2b3c4D5e6F7g8h9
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