/** Owner-scoped export of a Doc4CF operation on an immutable source archive. */
export interface Doc4cfReport {
  /** Digest of the worker version, input archive and operation options. */
  cacheKey: string
  /** SHA-256 of the input ZIP bytes. */
  sourceDigest: string
  /** Doc4CF operation used to create the export. */
  operation: string
  /** Base64-encoded ZIP containing the portable report files. */
  archiveBase64: string
  /** TEI validation outcome when applicable. */
  validationPassed: boolean | null
}
