<template>
  <div ref="chartContainer" class="chart-container"></div>
</template>

<script>
import * as d3 from 'd3';

export default {
  name: 'ChartComponent',
  props: {
    leftData: {
      type: Array,
      default: () => []
    },
    rightData: {
      type: Array,
      default: () => []
    }
  },
  mounted() {
    this.renderChart();
  },
  methods: {
    renderChart() {
      const combinedData = this.combineData(this.leftData, this.rightData);
      const width = this.$refs.chartContainer.clientWidth || 900; // Increased width
      const height = 500; // Increased height for better spacing
      const marginTop = 20;
      const marginRight = 10;
      const marginBottom = 150;  // Increased margin for better text visibility
      const marginLeft = 50;

      d3.select(this.$refs.chartContainer).selectAll("*").remove();

      const x0 = d3.scaleBand()
        .domain(combinedData.map(d => d.name))
        .range([marginLeft, width - marginRight])
        .padding(0.2);

      const x1 = d3.scaleBand()
        .domain(['left', 'right'])
        .range([0, x0.bandwidth()])
        .padding(0.05);

      const y = d3.scaleLinear()
        .domain([0, d3.max(combinedData, d => d3.max([d.left, d.right]))])
        .nice()
        .range([height - marginBottom, marginTop]);

      const color = d3.scaleOrdinal()
        .domain(['left', 'right'])
        .range(['#1f77b4', '#ff7f0e']);

      const svg = d3.select(this.$refs.chartContainer)
        .append("svg")
        .attr("width", width)
        .attr("height", height)
        .attr("viewBox", [0, 0, width, height]);

      const tooltip = d3.select(this.$refs.chartContainer)
        .append("div")
        .attr("class", "tooltip")
        .style("position", "absolute")
        .style("visibility", "hidden")
        .style("background", "white")
        .style("border", "1px solid #ddd")
        .style("padding", "5px");

      svg.append("g")
        .selectAll("g")
        .data(combinedData)
        .join("g")
          .attr("transform", d => `translate(${x0(d.name)},0)`)
        .selectAll("rect")
        .data(d => ['left', 'right'].map(key => ({ key, value: d[key], name: d.name })))
        .join("rect")
          .attr("x", d => x1(d.key))
          .attr("y", d => y(d.value))
          .attr("width", x1.bandwidth())
          .attr("height", d => y(0) - y(d.value))
          .attr("fill", d => color(d.key))
          .on("mouseover", (event, d) => {
            tooltip.style("visibility", "visible")
                   .text(`${d.name} (${d.key}): ${d.value}`);
          })
          .on("mousemove", (event) => {
            tooltip.style("top", (event.pageY - 5) + "px")
                   .style("left", (event.pageX + 5) + "px");
          })
          .on("mouseout", () => {
            tooltip.style("visibility", "hidden");
          });

      svg.append("g")
        .attr("transform", `translate(0,${height - marginBottom})`)
        .call(d3.axisBottom(x0))
        .selectAll("text")
          .attr("transform", "rotate(-40)")  // Adjusted rotation angle
          .style("text-anchor", "end")
          .attr("dx", "-0.8em")
          .attr("dy", "0.15em");

      svg.append("g")
        .attr("transform", `translate(${marginLeft},0)`)
        .call(d3.axisLeft(y));
    },
    combineData(leftData, rightData) {
      const leftMap = new Map(leftData.map(d => [d.lciaMethod_name, d.cF_EF31]));
      const rightMap = new Map(rightData.map(d => [d.lciaMethod_name, d.cF_EF31]));

      const combined = new Set([...leftMap.keys(), ...rightMap.keys()]);

      return Array.from(combined).map(name => ({
        name,
        left: leftMap.get(name) || 0,
        right: rightMap.get(name) || 0,
      }));
    }
  },
  watch: {
    leftData() {
      this.renderChart();
    },
    rightData() {
      this.renderChart();
    }
  }
};
</script>

<style scoped>
.chart-container {
  width: 100%;
  height: 500px;
  display: flex;
  justify-content: center;
  align-items: center;
}
.tooltip {
  pointer-events: none;
}
</style>
