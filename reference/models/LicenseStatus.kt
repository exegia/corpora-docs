@Serializable
enum class LicenseStatus {
    @SerialName("active") Active,
    @SerialName("retired") Retired,
    @SerialName("superseded") Superseded
}
