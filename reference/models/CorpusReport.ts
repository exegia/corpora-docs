/** Owner-scoped export of a corpus report operation on an immutable source archive. */
export interface CorpusReport {
  /** Digest of the worker version, input archive and operation options. */
  cacheKey: string
  /** SHA-256 of the input ZIP bytes. */
  sourceDigest: string
  /** Report operation used to create the export. */
  operation: string
  /** Base64-encoded ZIP containing the portable report files. */
  archiveBase64: string
  /** TEI validation outcome when applicable. */
  validationPassed: boolean | null
}
