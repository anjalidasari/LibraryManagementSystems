using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystems;
using LibraryManagementSystems.Services;

namespace LibraryManagementSystems.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet("GetMembers")]
        public async Task<IActionResult> GetMembers()
        {
            var members = await _memberService.GetAllMembersAsync();
            return Ok(members);
        }

        [HttpGet("GetMemberById")]
        public async Task<IActionResult> GetMemberById(int id)
        {
            var member = await _memberService.GetMemberByIdAsync(id);
            if (member == null)
                return NotFound();

            return Ok(member);
        }

        [HttpPost("AddMember")]
        public async Task<IActionResult> AddMember(Member member)
        {
            var addedMember = await _memberService.AddMemberAsync(member);
            return CreatedAtAction(nameof(GetMemberById), new { id = addedMember.MemberId }, addedMember);
        }
        [HttpPut("Updatemember")]
        public async Task<IActionResult> Updatemember(int id, Member member)
        {
            var updated = await _memberService.UpdateMemberAsync(id, member);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("Deletemember")]
        public async Task<IActionResult> Deletemember(int id)
        {
            await _memberService.DeleteMemberAsync(id);
            return NoContent();
        }
    }
}
