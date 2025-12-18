<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />

  <!-- Root -->
  <xsl:template match="/">
    <xsl:apply-templates select="VisitRecord/VisitDetails/Diagnoses" />
    <xsl:call-template name="ClinicalData" />
  </xsl:template>

  <!-- Diagnoses -->
  <xsl:template match="VisitRecord/VisitDetails/Diagnoses">
    <div class="section">
      <h3 class="section-header">Diagnoses</h3>
      <div class="section-content">
        <table class="data-table ">
          <tr>
            <th>Rank</th>
            <th>ICD Code</th>
            <th>Onset Date</th>
          </tr>

          <xsl:for-each select="Diagnosis">
            <xsl:sort select="Rank" data-type="number" />
            <xsl:variable name="onsetDateTime" select="OnsetDate"/>
            <tr>
              <td>
                <xsl:value-of select="Rank" />
              </td>
              <td>
                <xsl:value-of select="IcdCode"/>
              </td>
              <td>
                <xsl:value-of select="concat(substring($onsetDateTime, 6, 2), '/', substring($onsetDateTime, 9, 2), '/',substring($onsetDateTime, 1, 4))"/>
              </td>
            </tr>
          </xsl:for-each>
        </table>
      </div>
    </div>
  </xsl:template>

  <!-- Forms -->
  <xsl:template match="VisitRecord/Forms">
    <div class="metadata-forms">
      <xsl:apply-templates>
        <xsl:sort select="SortOrder" data-type="number" />
      </xsl:apply-templates>
    </div>
  </xsl:template>

  <!-- Form -->
  <xsl:template match="Form">
    <div class="metadata-form">
      <div class="metadata-form-header">
        <xsl:value-of select="Name" />
      </div>
      <div class="metadata-form-content">
        <xsl:apply-templates select="Tabs" />
      </div>

    </div>
  </xsl:template>

  <!-- Tabs -->
  <xsl:template match = "Tabs">
    <div class="metadata-tabs">
      <xsl:apply-templates>
        <xsl:sort select="SortOrder" data-type="number" />
      </xsl:apply-templates>
    </div>
  </xsl:template>

  <!-- Tab -->
  <xsl:template match = "Tab">
    <div class="metadata-tab">
      <div class="metadata-tab-header">
        <xsl:element name="a">
          <xsl:attribute name="id">
            <xsl:value-of select="Name"/>
          </xsl:attribute>
        </xsl:element>
        <xsl:value-of select="Name"/>
      </div>
      <div class="metadata-tab-content">
        <xsl:apply-templates select="Observations" />
      </div>
      <div class="metadata-tab-footer HideOnPrint">
        <xsl:element name="a">
          <xsl:attribute name="href">
            <xsl:text>#FormsNavigation</xsl:text>
          </xsl:attribute>
          <xsl:text>Forms Navigation</xsl:text>
        </xsl:element>
      </div>
    </div>
  </xsl:template>

  <!-- Observations -->
  <xsl:template match = "Observations">
    <div class="metadata-observations">
      <xsl:apply-templates>
        <xsl:sort select="SortOrder" data-type="number" />
      </xsl:apply-templates>
    </div>
  </xsl:template>

  <!-- Observation -->
  <xsl:template match="Observation">
    <xsl:variable name="isElbowForearm" select="boolean(Name = 'ElbowForearm')" />
    <xsl:choose>
      <xsl:when test="$isElbowForearm = 1">
        <xsl:call-template name="ObservationElbowForearm" />
      </xsl:when>
      <xsl:otherwise>
        <xsl:call-template name="ObservationDefault" />
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  <!-- Properties -->
  <xsl:template match = "Properties">
    <div class="metadata-properties">
      <xsl:apply-templates select="Property" />
    </div>
  </xsl:template>

  <!-- Property -->
  <xsl:template match = "Property">
    <div class="metadata-property">
      <label class="metadata-property-label-collection">
        <xsl:for-each select="Labels/Label[Category = 'Prompt']">
          <label class="metadata-property-label-prompt">
            <xsl:value-of select="Value" />
          </label>
        </xsl:for-each>

        <xsl:for-each select="Labels/Label[Category != 'Prompt' and Category != 'LabelAfter']">
          <label class="metadata-property-label-pre">
            <xsl:value-of select="Value" />
          </label>
        </xsl:for-each>
      </label>
      <label class="metadata-property-value">
        <xsl:value-of select="Value" />
      </label>

      <xsl:variable name="afterLabelCount" select="count(Labels/Label[Category = 'LabelAfter'])" />
      <xsl:choose>
        <xsl:when test="$afterLabelCount > 0">
          <label class="metadata-property-label-collection">
            <xsl:for-each select="Labels/Label[Category = 'LabelAfter']">
              <label class="metadata-property-label-post">
                <xsl:value-of select="Value" />
              </label>
            </xsl:for-each>
          </label>
        </xsl:when>
      </xsl:choose>
    </div>
  </xsl:template>


  <!-- Named templates -->
  <!-- Named template: ClinicalData -->
  <xsl:template name="ClinicalData">
    <div class="section">
      <h3 class="section-header">Clinical Data</h3>
      <div class="section-content">
        <xsl:call-template name="FormsNavigation" />
        <xsl:apply-templates select="VisitRecord/Forms" />
      </div>
    </div>
  </xsl:template>

  <!-- Named template: FormsNavigation -->
  <xsl:template name="FormsNavigation">
    <div class="forms-navigation HideOnPrint">
      <xsl:element name="a">
        <xsl:attribute name="id">
          <xsl:text>FormsNavigation</xsl:text>
        </xsl:attribute>
      </xsl:element>
      <div class="forms-navigation-header">Navigation</div>
      <div class="forms-navigation-content">
        <xsl:for-each select="VisitRecord/Forms/Form">
          <div class="forms-navigation-form">
            <xsl:value-of select="Name"/>
          </div>
          <div class="forms-navigation-tabs-active">
            <xsl:for-each select="Tabs/Tab">
              <div class="forms-navigation-tab">
                <xsl:element name="a">
                  <xsl:attribute name="href">
                    <xsl:text>#</xsl:text>
                    <xsl:value-of select="Name"/>
                  </xsl:attribute>
                  <xsl:value-of select="Name"/>
                </xsl:element>
              </div>
            </xsl:for-each>
          </div>
        </xsl:for-each>
      </div>
    </div>
  </xsl:template>

  <!-- Named template: Observation - Default -->
  <xsl:template name="ObservationDefault">
    <div class="metadata-observation">
      <xsl:for-each select="Labels/Label[Category = 'Header']">
        <div class="metadata-observation-header">
          <xsl:value-of select="Value" />
        </div>
      </xsl:for-each>

      <xsl:for-each select="Labels/Label[Category != 'Header' and Category != 'License']">
        <div class="metadata-observation-label">
          <xsl:value-of select="Value" />
        </div>
      </xsl:for-each>

      <xsl:apply-templates select="Properties" />

      <xsl:for-each select="Labels/Label[Category = 'License']">
        <p class="metadata-observation-license">
          <xsl:value-of select="Value" />
        </p>
      </xsl:for-each>
    </div>
  </xsl:template>

  <!-- Named template: Observation - Elbow\Forearm -->
  <xsl:template name="ObservationElbowForearm">
    <div class="metadata-observation">
      <xsl:for-each select="Properties/Property">
        <xsl:call-template name="PropertyElbowForearm" />
      </xsl:for-each>
    </div>
  </xsl:template>

  <!-- Named template: Property - Elbow\Forearm -->
  <xsl:template name="PropertyElbowForearm">
    <div class="metadata-property-joint">
      <label class="metadata-property-label-collection">
        <xsl:for-each select="Labels/Label[Category = 'Joint']">
          <label class="metadata-property-label-joints">
            <xsl:value-of select="Value" />
          </label>
        </xsl:for-each>
        <xsl:for-each select="Labels/Label[Category = 'Action']">
          <label class="metadata-property-label-joints">
            <xsl:value-of select="Value" />
          </label>
        </xsl:for-each>
        <xsl:for-each select="Labels/Label[Category = 'When']">
          <label class="metadata-property-label-joints">
            <xsl:value-of select="Value" />
          </label>
        </xsl:for-each>
        <xsl:for-each select="Labels/Label[Category = 'Measurement']">
          <label class="metadata-property-label-joints">
            <xsl:value-of select="Value" />
          </label>
        </xsl:for-each>
        <xsl:for-each select="Labels/Label[Category = 'Side']">
          <label class="metadata-property-label-joints">
            <xsl:value-of select="Value" />
          </label>
        </xsl:for-each>
      </label>

      <label class="metadata-property-value-joints">
        <xsl:value-of select="Value" />
      </label>
    </div>
  </xsl:template>
</xsl:stylesheet>