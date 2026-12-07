@Serializable
enum class LicenseConformance {
    @SerialName("not reviewed") NotReviewed,
    @SerialName("approved") Approved,
    @SerialName("rejected") Rejected
}
