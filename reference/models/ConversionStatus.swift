/// Client-side conversion tracking (corpora-py UploadStatus).
public enum ConversionStatus: String, Codable, Equatable, Sendable {
    case uploading = "uploading"
    case queued = "queued"
    case converting = "converting"
    case validating = "validating"
    case ready = "ready"
    case success = "success"
    case error = "error"
}
